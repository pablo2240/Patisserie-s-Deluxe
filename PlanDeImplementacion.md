# Plan de Implementación - Pastisserie Deluxe

Este documento contiene el plan detallado para implementar las mejoras y nuevas funcionalidades en el proyecto Pastisserie Deluxe.

---

## 1. Análisis del Proyecto

### 1.1 Arquitectura Actual

El proyecto sigue una arquitectura limpia (Clean Architecture) con la siguiente estructura:

```mermaid
graph TB
    A[Frontend - React/TypeScript/Vite] --> B[Backend - ASP.NET Core 8.0]
    B --> C[SQL Server LocalDB]
    B --> D[Servicios Externos - Email]
    
    subgraph "PastisserieAPI.API"
        E[Controllers]
        F[Middleware]
        G[Extensions]
    end
    
    subgraph "PastisserieAPI.Core"
        H[Entities]
        I[Interfaces]
        J[Enums]
    end
    
    subgraph "PastisserieAPI.Infrastructure"
        K[Data - EF Core]
        L[Repositories]
        M[Migrations]
    end
    
    subgraph "PastisserieAPI.Services"
        N[Services]
        O[DTOs]
        P[Validators]
        Q[Helpers]
    end
```

### 1.2 Stack Tecnológico

| Componente | Tecnología |
|------------|------------|
| Frontend | React 19, TypeScript, Vite 7, Tailwind CSS 4 |
| Backend | .NET 8.0, ASP.NET Core |
| Base de Datos | SQL Server (LocalDB) |
| ORM | Entity Framework Core 8.0 |
| Autenticación | JWT (Bearer Tokens) |
| Email | SMTP Gmail |

### 1.3 Estado Actual del Sistema de Pagos

- **Simulación**: El sistema actual utiliza un `PaymentSimulator` que simula pagos sin conexión a ningún procesador real
- **Métodos de Pago**: Existe la entidad `MetodoPagoUsuario` y `TipoMetodoPago` pero no están integradas con ningún gateway real
- **Flujo actual**: El checkout pasa por envío → pago simulado → éxito (sin procesamiento real)

---

## 2. Implementación de MercadoPago

### 2.1 Objetivo

Reemplazar el simulador de pagos actual con la integración completa de MercadoPago para procesar pagos reales con tarjetas de crédito/débito en Colombia.

### 2.2 Pasos de Implementación

#### Paso 1: Crear Cuenta en MercadoPago

1. Acceder a [MercadoPago Developers](https://www.mercadopago.com.co/developers)
2. Crear una cuenta de desarrollador
3. Acceder a "Credenciales" y obtener:
   - **ACCESS_TOKEN** (Producción)
   - **ACCESS_TOKEN** (Pruebas)
   - **CLIENT_ID** y **CLIENT_SECRET** (opcional)

#### Paso 2: Instalar Paquete NuGet

```bash
dotnet add package Mercadopago
```

O editar `PastisserieAPI.API/PastisserieAPI.API.csproj`:

```xml
<ItemGroup>
  <PackageReference Include="Mercadopago" Version="2.2.1" />
</ItemGroup>
```

#### Paso 3: Configurar appsettings.json

Agregar configuración de MercadoPago en `PastisserieAPI.API/appsettings.json`:

```json
{
  "MercadoPago": {
    "AccessToken": "TU_ACCESS_TOKEN_PRUEBAS",
    "PublicKey": "TU_PUBLIC_KEY_PRUEBAS",
    "IntegratorId": "TU_INTEGRATOR_ID",
    "ExpirationMinutes": 30,
    "NotificationUrl": "https://tu-dominio.com/api/pagos/webhook"
  },
  "Logging": { ... }
}
```

#### Paso 4: Crear Servicio de Pago

Crear `PastisserieAPI.Services/Services/MercadoPagoService.cs`:

```csharp
using Mercadopago.Config;
using Mercadopago.Resource.Payment;
using Mercadopago.Resource.Preference;
using PastisserieAPI.Services.DTOs.Request;
using PastisserieAPI.Services.DTOs.Response;
using PastisserieAPI.Services.Services.Interfaces;
using PastisserieAPI.Core.Entities;
using PastisserieAPI.Core.Interfaces;

namespace PastisserieAPI.Services.Services
{
    public class MercadoPagoService : IMercadoPagoService
    {
        private readonly IConfiguration _configuration;
        private readonly IUnitOfWork _unitOfWork;

        public MercadoPagoService(IConfiguration configuration, IUnitOfWork unitOfWork)
        {
            _configuration = configuration;
            _unitOfWork = unitOfWork;
            
            // Configurar MercadoPago
            var accessToken = _configuration["MercadoPago:AccessToken"];
            MPConf.SDKToken = accessToken;
            MPConf.SetBaseUrl("https://api.mercadopago.com");
        }

        public async Task<MercadoPagoPreferenceDto> CrearPreferenciaPagoAsync(
            int usuarioId, 
            decimal total, 
            string descripcion,
            int pedidoId)
        {
            var preference = new Preference
            {
                Items = new List<Mercadopago.Resource.Common.Item>
                {
                    new Mercadopago.Resource.Common.Item
                    {
                        Title = descripcion,
                        Quantity = 1,
                        UnitPrice = (decimal)total,
                        CurrencyId = "COP",
                        Description = $"Pedido #{pedidoId} - Pâtisserie Deluxe"
                    }
                },
                Payer = await GetPayerInfoAsync(usuarioId),
                PaymentMethods = new PaymentMethods
                {
                    ExcludedPaymentTypes = new List<ExcludedPaymentType>
                    {
                        new ExcludedPaymentType { Id = "ticket" },
                        new ExcludedPaymentType { Id = "bank_transfer" }
                    },
                    Installments = 12
                },
                ExternalReference = pedidoId.ToString(),
                Expires = true,
                ExpirationDateFrom = DateTime.UtcNow,
                ExpirationDateTo = DateTime.UtcNow.AddMinutes(
                    int.Parse(_configuration["MercadoPago:ExpirationMinutes"] ?? "30")
                ),
                NotificationUrl = _configuration["MercadoPago:NotificationUrl"],
                AutoReturn = AutoReturnType.approved
            };

            preference.Save();

            return new MercadoPagoPreferenceDto
            {
                PreferenceId = preference.Id,
                InitPoint = preference.InitPoint,
                SandboxInitPoint = preference.SandboxInitPoint
            };
        }

        public async Task<MercadoPagoPaymentResultDto> ProcesarWebhookAsync(string topic, string paymentId)
        {
            if (topic != "payment")
                return new MercadoPagoPaymentResultDto { Success = false };

            var payment = await Payment.FindByIdAsyncAsync(paymentId);
            
            if (payment == null)
                return new MercadoPagoPaymentResultDto { Success = false };

            var pedidoId = int.Parse(payment.ExternalReference);
            var pedido = await _unitOfWork.Pedidos.GetByIdAsync(pedidoId);

            if (pedido == null)
                return new MercadoPagoPaymentResultDto { Success = false };

            // Actualizar estado del pedido según resultado del pago
            bool exito = payment.Status == "approved";
            
            if (exito)
            {
                pedido.Estado = "Pendiente"; // Pedido confirmado tras pago exitoso
                pedido.Aprobado = true;
                pedido.FechaAprobacion = DateTime.UtcNow;
                
                // Guardar información del pago
                pedido.NotasCliente = (pedido.NotasCliente ?? "") + 
                    $"\n---Pago MercadoPago---\nPayment ID: {payment.Id}\nStatus: {payment.Status}\nMétodo: {payment.PaymentMethodId}";
            }
            else
            {
                pedido.Estado = "Cancelado";
                pedido.NotasCliente = (pedido.NotasCliente ?? "") + 
                    $"\n---Pago Fallido---\nPayment ID: {payment.Id}\nStatus: {payment.Status}\nStatus Detail: {payment.StatusDetail}";
            }

            await _unitOfWork.Pedidos.UpdateAsync(pedido);
            await _unitOfWork.SaveChangesAsync();

            return new MercadoPagoPaymentResultDto
            {
                Success = true,
                PedidoId = pedidoId,
                PaymentId = payment.Id.ToString(),
                Status = payment.Status,
                StatusDetail = payment.StatusDetail
            };
        }

        public async Task<bool> SolicitarReembolsoAsync(int pedidoId, string motivo)
        {
            var pedido = await _unitOfWork.Pedidos.GetByIdAsync(pedidoId);
            if (pedido == null) return false;

            // Extraer payment ID de las notas
            var notas = pedido.NotasCliente ?? "";
            var paymentIdMatch = System.Text.RegularExpressions.Regex.Match(notas, @"Payment ID:\s*(\d+)");
            
            if (!paymentIdMatch.Success)
                return false;

            var paymentId = paymentIdMatch.Groups[1].Value;
            
            try
            {
                var refund = new Mercadopago.Resource.Refund.Refund
                {
                    PaymentId = long.Parse(paymentId),
                    Amount = (decimal)pedido.Total
                };
                
                refund.Save();
                
                pedido.Estado = "Cancelado";
                pedido.NotasCliente += $"\n---Reembolso solicitado---\nMotivo: {motivo}\nRefund ID: {refund.Id}";
                await _unitOfWork.Pedidos.UpdateAsync(pedido);
                await _unitOfWork.SaveChangesAsync();
                
                return true;
            }
            catch
            {
                return false;
            }
        }

        private async Task<Mercadopago.Resource.Common.Payer> GetPayerInfoAsync(int usuarioId)
        {
            var usuario = await _unitOfWork.Users.GetByIdAsync(usuarioId);
            
            return new Mercadopago.Resource.Common.Payer
            {
                Email = usuario?.Email ?? "correo@ejemplo.com",
                Name = usuario?.Nombre ?? "Cliente",
                Surname = usuario?.Apellido ?? ""
            };
        }
    }
}
```

#### Paso 5: Crear Interfaces y DTOs

Crear `PastisserieAPI.Services/Services/Interfaces/IMercadoPagoService.cs`:

```csharp
using PastisserieAPI.Services.DTOs.Response;

namespace PastisserieAPI.Services.Services.Interfaces
{
    public interface IMercadoPagoService
    {
        Task<MercadoPagoPreferenceDto> CrearPreferenciaPagoAsync(
            int usuarioId, 
            decimal total, 
            string descripcion,
            int pedidoId);
        
        Task<MercadoPagoPaymentResultDto> ProcesarWebhookAsync(string topic, string paymentId);
        
        Task<bool> SolicitarReembolsoAsync(int pedidoId, string motivo);
    }
}
```

Crear DTOs en `PastisserieAPI.Services/DTOs/Response/`:

```csharp
namespace PastisserieAPI.Services.DTOs.Response
{
    public class MercadoPagoPreferenceDto
    {
        public string PreferenceId { get; set; } = string.Empty;
        public string InitPoint { get; set; } = string.Empty;
        public string SandboxInitPoint { get; set; } = string.Empty;
    }

    public class MercadoPagoPaymentResultDto
    {
        public bool Success { get; set; }
        public int? PedidoId { get; set; }
        public string? PaymentId { get; set; }
        public string? Status { get; set; }
        public string? StatusDetail { get; set; }
    }
}
```

#### Paso 6: Registrar Servicio en DependencyInjection

Editar `PastisserieAPI.API/Extensions/DependencyInjection.cs`:

```csharp
services.AddScoped<IMercadoPagoService, MercadoPagoService>();
```

#### Paso 7: Crear Controlador de Pagos

Crear `PastisserieAPI.API/Controllers/PagosController.cs`:

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PastisserieAPI.Services.DTOs.Common;
using PastisserieAPI.Services.Services.Interfaces;
using PastisserieAPI.Services.DTOs.Request;
using System.Security.Claims;

namespace PastisserieAPI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PagosController : ControllerBase
    {
        private readonly IMercadoPagoService _mercadoPagoService;
        private readonly IConfiguration _configuration;

        public PagosController(
            IMercadoPagoService mercadoPagoService,
            IConfiguration configuration)
        {
            _mercadoPagoService = mercadoPagoService;
            _configuration = configuration;
        }

        /// <summary>
        /// Inicia el proceso de pago con MercadoPago
        /// </summary>
        [HttpPost("crear-preferencia")]
        [Authorize]
        public async Task<IActionResult> CrearPreferencia([FromBody] CrearPagoRequestDto request)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
                return Unauthorized(ApiResponse<string>.ErrorResponse("Usuario no identificado"));

            var preferencia = await _mercadoPagoService.CrearPreferenciaPagoAsync(
                userId,
                request.Total,
                request.Descripcion,
                request.PedidoId
            );

            // Devolver la URL de pago según entorno
            var isProduction = !_configuration.GetValue<bool>("MercadoPago:EsPrueba", true);
            var paymentUrl = isProduction ? preferencia.InitPoint : preferencia.SandboxInitPoint;

            return Ok(ApiResponse<object>.SuccessResponse(new
            {
                preferenceId = preferencia.PreferenceId,
                paymentUrl = paymentUrl,
                publicKey = _configuration["MercadoPago:PublicKey"]
            }));
        }

        /// <summary>
        /// Webhook de MercadoPago para notificaciones de pago
        /// </summary>
        [HttpPost("webhook")]
        [AllowAnonymous]
        public async Task<IActionResult> Webhook()
        {
            // Obtener datos del webhook
            var topic = Request.Form["type"].ToString();
            var paymentId = Request.Form["data.id"].ToString();

            if (string.IsNullOrEmpty(topic) || string.IsNullOrEmpty(paymentId))
            {
                // Intentar leer del body
                using var reader = new StreamReader(Request.Body);
                var body = await reader.ReadToEndAsync();
                // Procesar JSON si es necesario
            }

            var resultado = await _mercadoPagoService.ProcesarWebhookAsync(topic, paymentId);
            
            return Ok(new { received = true, success = resultado.Success });
        }

        /// <summary>
        /// Solicitar reembolso de un pedido
        /// </summary>
        [HttpPost("reembolso/{pedidoId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SolicitarReembolso(int pedidoId, [FromBody] ReembolsoRequestDto request)
        {
            var resultado = await _mercadoPagoService.SolicitarReembolsoAsync(pedidoId, request.Motivo);
            
            if (!resultado)
                return BadRequest(ApiResponse<string>.ErrorResponse("No se pudo procesar el reembolso"));
            
            return Ok(ApiResponse<string>.SuccessResponse(null, "Reembolso solicitado exitosamente"));
        }
    }
}
```

#### Paso 8: Actualizar Frontend para MercadoPago

Modificar `pastisserie-front/src/components/PaymentSimulator.tsx` para usar el SDK de MercadoPago:

```typescript
import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { FiCreditCard, FiLock, FiCheckCircle, FiLoader, FiX } from 'react-icons/fi';
import toast from 'react-hot-toast';
import { orderService } from '../services/orderService';
import api from '../api/axios';

interface PaymentSimulatorProps {
  amount: number;
  onSuccess: () => void;
  onCancel: () => void;
}

const PaymentSimulator = ({ amount, onSuccess, onCancel }: PaymentSimulatorProps) => {
  const [cardNumber, setCardNumber] = useState('');
  const [expiry, setExpiry] = useState('');
  const [cvc, setCvc] = useState('');
  const [name, setName] = useState('');
  const [isProcessing, setIsProcessing] = useState(false);
  const [isSuccess, setIsSuccess] = useState(false);
  const [useMercadoPago, setUseMercadoPago] = useState(true);
  const [preferenceId, setPreferenceId] = useState<string | null>(null);

  // Iniciar preferencia de pago con MercadoPago
  useEffect(() => {
    if (useMercadoPago) {
      initMercadoPagoPayment();
    }
  }, [useMercadoPago, amount]);

  const initMercadoPagoPayment = async () => {
    try {
      // Obtener el preference ID del backend
      const response = await api.post('/pagos/crear-preferencia', {
        total: amount,
        descripcion: 'Pedido Pâtisserie Deluxe',
        pedidoId: 0 // Se obtendrá del response del pedido
      });
      
      if (response.data.success) {
        setPreferenceId(response.data.data.preferenceId);
      }
    } catch (error) {
      console.error('Error al crear preferencia:', error);
    }
  };

  // ... resto del código del componente
};

export default PaymentSimulator;
```

#### Paso 9: Configurar Webhook en ngrok/Azure

El webhook requiere una URL pública. Con ngrok configurado (ver sección 3), la URL será algo como:
`https://tu-subdominio.ngrok-free.app/api/pagos/webhook`

### 2.3 Consideraciones de Seguridad

1. **Validación de Webhook**: Verificar que la request venga realmente de MercadoPago
2. **Tokens en Azure Key Vault**: Al desplegar, guardar tokens en Azure Key Vault
3. ** idempotencia**: Manejar correctamente webhooks duplicados
4. **Logging**: Registrar todas las transacciones para auditoría

---

## 3. Configuración de ngrok

### 3.1 Objetivo

Crear un tunnel seguro que permita probar el proyecto en un entorno de producción local accesible externamente, facilitando la verificación de integraciones con MercadoPago y otras APIs.

### 3.2 Instalación

#### Windows (PowerShell)

```powershell
# Usando winget
winget install ngrok.ngrok

# O descargar manualmente desde https://ngrok.com/download
```

#### Verificar instalación

```bash
ngrok version
```

### 3.3 Configuración

#### Paso 1: Autenticar ngrok

```bash
ngrok config add-authtoken TU_AUTH_TOKEN
```

(Obtener el token desde [ngrok Dashboard](https://dashboard.ngrok.com/auth))

#### Paso 2: Crear script de inicio

Crear `start-with-tunnel.ps1` en la raíz del proyecto:

```powershell
# start-with-tunnel.ps1
param(
    [int]$BackendPort = 5000,
    [int]$FrontendPort = 5173
)

Write-Host "🚀 Iniciando ngrok tunnel..." -ForegroundColor Cyan

# Iniciar ngrok en segundo plano
Start-Process -FilePath "ngrok" -ArgumentList "http", "$BackendPort", "--domain=tu-subdominio.ngrok-free.app" -NoNewWindow

# Esperar a que ngrok esté listo
Start-Sleep -Seconds 5

# Obtener URL de ngrok
$ngrokUrl = (Invoke-WebRequest -Uri "http://localhost:4040/api/tunnels" -UseBasicParsing).Content | ConvertFrom-Json | Select-Object -ExpandProperty tunnels | Where-Object { $_.proto -eq "https" } | Select-Object -ExpandProperty public_url

if ($ngrokUrl) {
    Write-Host "✅ Tunnel ngrok activo: $ngrokUrl" -ForegroundColor Green
    
    # Guardar URL para uso posterior
    $ngrokUrl | Out-File -FilePath ".ngrok-url" -Encoding UTF8
    
    # Actualizar temporalmente appsettings con URL de ngrok
    $appsettings = Get-Content "PastisserieAPI.API\appsettings.json" -Raw | ConvertFrom-Json
    $appsettings.MercadoPago.NotificationUrl = "$ngrokUrl/api/pagos/webhook"
    $appsettings | ConvertTo-Json -Depth 10 | Set-Content "PastisserieAPI.API\appsettings.json"
    
    Write-Host "🔗 Webhook de pago configurado: $ngrokUrl/api/pagos/webhook" -ForegroundColor Yellow
} else {
    Write-Host "⚠️ No se pudo obtener la URL de ngrok" -ForegroundColor Red
}

# Mantener la terminal abierta
Write-Host "`nPresiona Ctrl+C para detener..." -ForegroundColor Gray
```

### 3.4 Uso del Tunnel

#### Iniciar el proyecto completo

```powershell
# Terminal 1: Backend
cd PastisserieAPI.API
dotnet run

# Terminal 2: Frontend
cd pastisserie-front
npm run dev

# Terminal 3: ngrok
ngrok http 5000
```

#### URLs generadas

- Backend API: `https://xxxx.ngrok-free.app`
- Webhook MercadoPago: `https://xxxx.ngrok-free.app/api/pagos/webhook`
- Frontend: `https://xxxx.ngrok-free.app` (requiere configuración adicional)

### 3.5 Configuración de Dominio Personalizado (Opcional)

Para usar un dominio propio:

```bash
ngrok http 5000 --domain=mi-pasteleria.ngrok-free.app
```

### 3.6 Configuración en MercadoPago

1. Ir a [MercadoPago Developers](https://www.mercadopago.com.co/developers/panel)
2. Seleccionar tu aplicación
3. Ir a "Webhooks"
4. Configurar URL: `https://tu-subdominio.ngrok-free.app/api/pagos/webhook`
5. Seleccionar eventos: `payment.created`, `payment.updated`

---

## 4. Configuración para Azure

### 4.1 Servicios de Azure Requeridos

| Servicio | Propósito | Tier Recomendado |
|----------|-----------|------------------|
| Azure App Service | Hospedaje de API y Frontend | Standard S1 |
| Azure SQL Database | Base de datos | Basic/S0 |
| Azure Blob Storage | Almacenamiento de imágenes | Standard LRS |
| Azure Key Vault | Almacenamiento de secretos | Standard |
| Azure CDN | Entrega de contenido estático | Verizon Standard |

### 4.2 Archivos de Configuración

#### azure.yaml (Azure Pipelines)

Crear `azure.yaml` en la raíz:

```yaml
trigger:
  - main

pr: none

variables:
  azureSubscription: 'Tu-Azure-Subscription'
  webAppName: 'pastisserie-deluxe'
  slotName: 'staging'
  buildConfiguration: 'Release'

stages:
  - stage: Build
    displayName: 'Build and Test'
    jobs:
      - job: BuildBackend
        displayName: 'Build .NET API'
        pool:
          vmImage: 'ubuntu-latest'
        steps:
          - task: UseDotNet@2
            displayName: 'Use .NET 8'
            inputs:
              packageType: 'sdk'
              version: '8.0.x'
          
          - task: DotNetCoreCLI@2
            displayName: 'Restore'
            inputs:
              command: 'restore'
              projects: '**/*.csproj'
          
          - task: DotNetCoreCLI@2
            displayName: 'Build'
            inputs:
              command: 'build'
              projects: '**/*.csproj'
              arguments: '--configuration $(buildConfiguration)'
          
          - task: DotNetCoreCLI@2
            displayName: 'Publish'
            inputs:
              command: 'publish'
              publishWebProjects: true
              arguments: '--configuration $(buildConfiguration) --output $(Build.ArtifactStagingDirectory)/api'

          - publish: $(Build.ArtifactStagingDirectory)/api
            artifact: api

      - job: BuildFrontend
        displayName: 'Build React Frontend'
        pool:
          vmImage: 'ubuntu-latest'
        steps:
          - task: NodeTool@0
            displayName: 'Use Node 20'
            inputs:
              versionSpec: '20.x'
          
          - task: Npm@1
            displayName: 'Install'
            inputs:
              command: 'install'
              workingDir: 'pastisserie-front'
          
          - task: Npm@1
            displayName: 'Build'
            inputs:
              command: 'custom'
              customCommand: 'run build'
              workingDir: 'pastisserie-front'
          
          - publish: pastisserie-front/dist
            artifact: frontend

  - stage: Deploy
    displayName: 'Deploy to Azure'
    dependsOn: Build
    jobs:
      - deployment: DeployWebApp
        displayName: 'Deploy Web App'
        environment: 'production'
        pool:
          vmImage: 'ubuntu-latest'
        strategy:
          runOnce:
            deploy:
              steps:
                - task: AzureWebApp@1
                  displayName: 'Deploy API'
                  inputs:
                    azureSubscription: $(azureSubscription)
                    appType: 'webApp'
                    appName: '$(webAppName)-api'
                    package: '$(Pipeline.Workspace)/api/**/*.zip'
                    deploymentMethod: 'auto'
                
                - task: AzureStaticWebApp@0
                  displayName: 'Deploy Frontend'
                  inputs:
                    azureSubscription: $(azureSubscription)
                    app_name: '$(webAppName)-web'
                    output_location: '/'
                    app_location: 'pastisserie-front'
```

### 4.3 Bicep/Terraform para Infraestructura

Crear `main.bicep` para desplegar infraestructura:

```bicep
// main.bicep
param location string = 'eastus'
param appName string = 'pastisserie-deluxe'

// Key Vault
resource keyVault 'Microsoft.KeyVault/vaults@2023-02-01' = {
  name: '${appName}-kv'
  location: location
  properties: {
    sku: { name: 'standard' }
    tenantId: subscription().tenantId
    enableRbacAuthorization: true
  }
}

// SQL Database
resource sqlServer 'Microsoft.Sql/servers@2023-02-01-preview' = {
  name: '${appName}-sql'
  location: location
  properties: {
    administratorLogin: 'sqlAdmin'
    administratorLoginPassword: 'TemporalPassword123!'
  }
}

resource sqlDb 'Microsoft.Sql/servers/databases@2023-02-01-preview' = {
  parent: sqlServer
  name: 'pastisserieDB'
  location: location
  sku: {
    name: 'S0'
    tier: 'Standard'
  }
}

// App Service Plan
resource appServicePlan 'Microsoft.Web/serverfarms@2022-09-01' = {
  name: '${appName}-asp'
  location: location
  sku: {
    name: 'S1'
    tier: 'Standard'
    capacity: 1
  }
}

// Web App - API
resource webAppApi 'Microsoft.Web/sites@2022-09-01' = {
  name: '${appName}-api'
  location: location
  kind: 'api'
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    serverFarmId: appServicePlan.id
    httpsOnly: true
  }
}

// Web App - Frontend
resource webAppFrontend 'Microsoft.Web/sites@2022-09-01' = {
  name: '${appName}-web'
  location: location
  kind: 'app'
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    serverFarmId: appServicePlan.id
    httpsOnly: true
  }
}

// Storage Account
resource storageAccount 'Microsoft.Storage/storageAccounts@2023-01-01' = {
  name: '${appName}storage'
  location: location
  sku: {
    name: 'Standard_LRS'
  }
  kind: 'StorageV2'
}

output keyVaultUri string = keyVault.properties.vaultUri
output sqlConnectionString string = 'Server=${sqlServer.name}.database.windows.net;Database=${sqlDb.name};User Id==TemporalPassword123sqlAdmin;Password!'
output webAppApiUri string = webAppApi.properties.defaultHostName
output webAppFrontendUri string = webAppFrontend.properties.defaultHostName
```

### 4.4 Configuration de App Service

#### appsettings.json para Azure

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "@Microsoft.KeyVault(SecretUri=https://pastisserie-deluxe-kv.vault.azure.net/secrets/ConnectionStrings--DefaultConnection/)"
  },
  "JwtSettings": {
    "SecretKey": "@Microsoft.KeyVault(SecretUri=https://pastisserie-deluxe-kv.vault.azure.net/secrets/JwtSettings--SecretKey/)",
    "Issuer": "PastisserieAPI",
    "Audience": "PastisserieClients",
    "ExpirationMinutes": 60
  },
  "MercadoPago": {
    "AccessToken": "@Microsoft.KeyVault(SecretUri=https://pastisserie-deluxe-kv.vault.azure.net/secrets/MercadoPago--AccessToken/)",
    "PublicKey": "@Microsoft.KeyVault(SecretUri=https://pastisserie-deluxe-kv.vault.azure.net/secrets/MercadoPago--PublicKey/)",
    "EsPrueba": false,
    "NotificationUrl": "https://api.pastisserie-deluxe.com/api/pagos/webhook"
  },
  "Smtp": {
    "Host": "@Microsoft.KeyVault(SecretUri=https://pastisserie-deluxe-kv.vault.azure.net/secrets/Smtp--Host/)",
    "Port": 587,
    "User": "@Microsoft.KeyVault(SecretUri=https://pastisserie-deluxe-kv.vault.azure.net/secrets/Smtp--User/)",
    "Password": "@Microsoft.KeyVault(SecretUri=https://pastisserie-deluxe-kv.vault.azure.net/secrets/Smtp--Password/)",
    "EnableSsl": true,
    "From": "patisseriesdeluxe@gmail.com",
    "FromName": "Pâtisserie Deluxe"
  },
  "AzureStorage": {
    "ConnectionString": "@Microsoft.KeyVault(SecretUri=https://pastisserie-deluxe-kv.vault.azure.net/secrets/AzureStorage--ConnectionString/)",
    "ContainerName": "images"
  },
  "FrontendUrl": "https://pastisserie-deluxe.com"
}
```

### 4.5 Configuración de Variables de Entorno en Azure

```bash
# Azure CLI
az webapp config appsettings set \
  --resource-group pastisserie-deluxe-rg \
  --name pastisserie-deluxe-api \
  --settings \
    ASPNETCORE_ENVIRONMENT=Production \
    ConnectionStrings__DefaultConnection="Server=..." \
    JwtSettings__SecretKey="..." \
    MercadoPago__AccessToken="..." \
    MercadoPago__EsPrueba=false
```

### 4.6 Configuración de Redes

```bicep
// Agregar al main.bicep para VNet Integration
resource webAppVnet 'Microsoft.Web/sites/virtualNetworkConnections@2022-09-01' = {
  parent: webAppApi
  name: 'vnet-integration'
  properties: {
    vnetResourceId: '/subscriptions/{sub-id}/resourceGroups/{rg}/providers/Microsoft.Network/virtualNetworks/{vnet-name}'
    subnetResourceId: '/subscriptions/{sub-id}/resourceGroups/{rg}/providers/Microsoft.Network/virtualNetworks/{vnet-name}/subnets/api-subnet'
  }
}
```

### 4.7 Configuración de Autoescalado

```json
// host.json para Azure Functions (si se usa)
{
  "version": "2.0",
  "logging": {
    "logLevel": {
      "Default": "Information"
    }
  },
  "extensions": {
    "http": {
      "routePrefix": "api"
    }
  }
}
```

### 4.8 Script de Despliegue Manual

```bash
# 1. Compilar y publicar
dotnet publish -c Release -o ./publish

# 2. Crear ZIP
Compress-Archive -Path "./publish/*" -DestinationPath "./deploy.zip"

# 3. Desplegar a Azure
az webapp deployment source config-zip \
  --resource-group pastisserie-deluxe-rg \
  --name pastisserie-deluxe-api \
  --src ./deploy.zip

# 4. Aplicar migraciones
az webapp exec \
  --resource-group pastisserie-deluxe-rg \
  --name pastisserie-deluxe-api \
  --command "dotnet PastisserieAPI.API.dll"
```

---

## 5. Containerización con Docker

### 5.1 Dockerfile para Backend

Crear `PastisserieAPI.API/Dockerfile`:

```dockerfile
# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar soluciones y proyectos
COPY ["PastisserieAPI.sln", "./"]
COPY ["PastisserieAPI.API/PastisserieAPI.API.csproj", "PastisserieAPI.API/"]
COPY ["PastisserieAPI.Core/PastisserieAPI.Core.csproj", "PastisserieAPI.Core/"]
COPY ["PastisserieAPI.Infrastructure/PastisserieAPI.Infrastructure.csproj", "PastisserieAPI.Infrastructure/"]
COPY ["PastisserieAPI.Services/PastisserieAPI.Services.csproj", "PastisserieAPI.Services/"]

# Restaurar dependencias
RUN dotnet restore "PastisserieAPI.API/PastisserieAPI.API.csproj"

# Copiar todo el código
COPY . .

# Compilar
WORKDIR "/src/PastisserieAPI.API"
RUN dotnet build "PastisserieAPI.API.csproj" -c Release -o /app/build

# Publicar
RUN dotnet publish "PastisserieAPI.API.csproj" -c Release -o /app/publish

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Instalar libgdiplus para System.Drawing (necesario para algunos paquetes)
RUN apt-get update && apt-get install -y libgdiplus && rm -rf /var/lib/apt/lists/*

# Crear usuario no-root
RUN groupadd -r appgroup && useradd -r -g appgroup appuser

# Copiar archivos publicados
COPY --from=build /app/publish .

# Establecer permisos
RUN chown -R appuser:appgroup /app

# Cambiar a usuario no-root
USER appuser

# Exponer puerto
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
  CMD curl -f http://localhost:8080/health || exit 1

# Punto de entrada
ENTRYPOINT ["dotnet", "PastisserieAPI.API.dll"]
```

### 5.2 Dockerfile para Frontend

Crear `pastisserie-front/Dockerfile`:

```dockerfile
# Stage 1: Build
FROM node:20-alpine AS build
WORKDIR /app

# Instalar pnpm
RUN npm install -g pnpm

# Copiar package.json y pnpm-lock.yaml
COPY package.json pnpm-lock.yaml ./

# Instalar dependencias
RUN pnpm install --frozen-lockfile

# Copiar código fuente
COPY . .

# Variables de entorno para build
ENV VITE_API_URL=https://api.pastisserie-deluxe.com

# Compilar
RUN pnpm build

# Stage 2: Servir con Nginx
FROM nginx:alpine AS final

# Copiar configuración de nginx
COPY nginx.conf /etc/nginx/nginx.conf

# Copiar archivos estáticos del build
COPY --from=build /app/dist /usr/share/nginx/html

# Exponer puerto
EXPOSE 80

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
  CMD wget --no-verbose --tries=1 --spider http://localhost/ || exit 1

# Iniciar nginx
CMD ["nginx", "-g", "daemon off;"]
```

### 5.3 nginx.conf para Frontend

Crear `pastisserie-front/nginx.conf`:

```nginx
events {
    worker_connections 1024;
}

http {
    include /etc/nginx/mime.types;
    default_type application/octet-stream;

    server {
        listen 80;
        server_name localhost;
        root /usr/share/nginx/html;
        index index.html;

        # Compression
        gzip on;
        gzip_vary on;
        gzip_min_length 1024;
        gzip_proxied any;
        gzip_types text/plain text/css text/xml text/javascript application/javascript application/json application/xml+rss;
        gzip_comp_level 6;

        # Security headers
        add_header X-Frame-Options "SAMEORIGIN" always;
        add_header X-Content-Type-Options "nosniff" always;
        add_header X-XSS-Protection "1; mode=block" always;

        # Frontend SPA - todas las rutas van a index.html
        location / {
            try_files $uri $uri/ /index.html;
        }

        # Proxy API calls
        location /api/ {
            proxy_pass http://backend:8080/api/;
            proxy_http_version 1.1;
            proxy_set_header Upgrade $http_upgrade;
            proxy_set_header Connection 'upgrade';
            proxy_set_header Host $host;
            proxy_set_header X-Real-IP $remote_addr;
            proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
            proxy_set_header X-Forwarded-Proto $scheme;
            proxy_cache_bypass $http_upgrade;
        }

        # Cache archivos estáticos
        location ~* \.(js|css|png|jpg|jpeg|gif|ico|svg|woff|woff2)$ {
            expires 1y;
            add_header Cache-Control "public, immutable";
        }
    }
}
```

### 5.4 Docker Compose

Crear `docker-compose.yml` en la raíz:

```yaml
version: '3.8'

services:
  # Base de datos SQL Server
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    container_name: pastisserie-sqlserver
    environment:
      - ACCEPT_EULA=Y
      - SA_PASSWORD=Password123!
      - MSSQL_PID=Developer
    ports:
      - "1433:1433"
    volumes:
      - sqlserver_data:/var/opt/mssql
    networks:
      - pastisserie-network
    healthcheck:
      test: /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P Password123! -Q "SELECT 1" -C || exit 1
      interval: 10s
      timeout: 3s
      retries: 5

  # Backend API
  backend:
    build:
      context: .
      dockerfile: PastisserieAPI.API/Dockerfile
    container_name: pastisserie-api
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
      - ConnectionStrings__DefaultConnection=Server=sqlserver;Database=PastisserieDB;User Id=sa;Password=Password123!;TrustServerCertificate=True
      - JwtSettings__SecretKey=TuClaveSecretaSuperSeguraDeAlMenos32CaracteresParaPastisserieAPI2026
      - JwtSettings__Issuer=PastisserieAPI
      - JwtSettings__Audience=PastisserieClients
      - Smtp__Host=smtp.gmail.com
      - Smtp__Port=587
      - Smtp__User=patisseriesdeluxe@gmail.com
      - Smtp__Password=mnukwgejuzklpfiq
      - Smtp__EnableSsl=true
      - FrontendUrl=http://localhost:5173
      - MercadoPago__AccessToken=TEST-xxx
      - MercadoPago__PublicKey=TEST-xxx
      - MercadoPago__EsPrueba=true
      - MercadoPago__NotificationUrl=http://localhost:5000/api/pagos/webhook
    ports:
      - "5000:8080"
    depends_on:
      sqlserver:
        condition: service_healthy
    networks:
      - pastisserie-network
    restart: unless-stopped

  # Frontend
  frontend:
    build:
      context: ./pastisserie-front
      dockerfile: Dockerfile
    container_name: pastisserie-web
    environment:
      - VITE_API_URL=http://localhost:5000
    ports:
      - "8080:80"
    depends_on:
      - backend
    networks:
      - pastisserie-network
    restart: unless-stopped

  # ngrok (opcional, para desarrollo)
  # ngrok:
  #   image: ngrok/ngrok:latest
  #   container_name: pastisserie-ngrok
  #   command: http backend:8080 --domain=tu-subdominio.ngrok-free.app
  #   environment:
  #     - NGROK_AUTHTOKEN=tu-auth-token
  #   ports:
  #     - "4040:4040"
  #   networks:
  #     - pastisserie-network

networks:
  pastisserie-network:
    driver: bridge

volumes:
  sqlserver_data:
```

### 5.5 docker-compose.override.yml (Desarrollo)

Crear `docker-compose.override.yml` para configuración de desarrollo:

```yaml
version: '3.8'

services:
  backend:
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
      - Logging__LogLevel__Default=Debug
    volumes:
      - ./PastisserieAPI.API:/app
    command: dotnet watch --project PastisserieAPI.API.csproj

  frontend:
    environment:
      - VITE_API_URL=http://localhost:5000
    volumes:
      - ./pastisserie-front:/app
      - /app/node_modules
    command: pnpm dev --host
```

### 5.6 Docker Compose para Producción

Crear `docker-compose.prod.yml`:

```yaml
version: '3.8'

services:
  backend:
    restart: always
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
    healthcheck:
      test: ["CMD", "curl", "-f", "http://localhost:8080/health"]
      interval: 30s
      timeout: 10s
      retries: 3
      start_period: 40s

  frontend:
    restart: always

  # SQL Server en producción (considerar Azure SQL)
  sqlserver:
    restart: always
```

### 5.7 Script de Gestión Docker

Crear `scripts/docker-manage.ps1`:

```powershell
# scripts/docker-manage.ps1

param(
    [Parameter(Position=0)]
    [ValidateSet('up', 'down', 'build', 'logs', 'rebuild', 'clean')]
    [string]$Action = 'up'
)

$ErrorActionPreference = "Stop"

function Ensure-DockerRunning {
    if (-not (Get-Process com.docker.service -ErrorAction SilentlyContinue)) {
        Write-Host "Starting Docker Desktop..." -ForegroundColor Yellow
        Start-Process "C:\Program Files\Docker\Docker\Docker Desktop.exe"
        Write-Host "Waiting for Docker to start..." -ForegroundColor Yellow
        Start-Sleep -Seconds 15
    }
}

switch ($Action) {
    'up' {
        Ensure-DockerRunning
        Write-Host "🚀 Starting containers..." -ForegroundColor Cyan
        docker-compose up -d
        Write-Host "✅ Containers started!" -ForegroundColor Green
        Write-Host "  - Frontend: http://localhost:8080" -ForegroundColor Gray
        Write-Host "  - API: http://localhost:5000" -ForegroundColor Gray
        Write-Host "  - SQL Server: localhost:1433" -ForegroundColor Gray
    }

    'down' {
        Write-Host "🛑 Stopping containers..." -ForegroundColor Cyan
        docker-compose down
        Write-Host "✅ Containers stopped!" -ForegroundColor Green
    }

    'build' {
        Write-Host "🔨 Building containers..." -ForegroundColor Cyan
        docker-compose build --no-cache
        Write-Host "✅ Build complete!" -ForegroundColor Green
    }

    'rebuild' {
        Write-Host "🔨 Rebuilding containers..." -ForegroundColor Cyan
        docker-compose down
        docker-compose build --no-cache
        docker-compose up -d
        Write-Host "✅ Rebuild complete!" -ForegroundColor Green
    }

    'logs' {
        Write-Host "📋 Container logs:" -ForegroundColor Cyan
        docker-compose logs -f
    }

    'clean' {
        Write-Host "🧹 Cleaning up..." -ForegroundColor Cyan
        docker-compose down -v
        docker system prune -f
        Write-Host "✅ Clean complete!" -ForegroundColor Green
    }
}
```

### 5.8 Uso de Docker

```bash
# Desarrollo
docker-compose up -d

# Ver logs
docker-compose logs -f backend

# Detener
docker-compose down

# Producción
docker-compose -f docker-compose.yml -f docker-compose.prod.yml up -d
```

---

## 6. Resumen de Variables de Entorno

### 6.1 Variables Requeridas

| Variable | Descripción | Ejemplo |
|----------|-------------|---------|
| `ASPNETCORE_ENVIRONMENT` | Entorno de ejecución | Development/Production |
| `ConnectionStrings__DefaultConnection` | String de conexión BD | Server=... |
| `JwtSettings__SecretKey` | Clave secreta JWT (mín 32 caracteres) | ... |
| `JwtSettings__Issuer` | Emisor del token | PastisserieAPI |
| `JwtSettings__Audience` | Audiencia del token | PastisserieClients |
| `Smtp__Host` | Servidor SMTP | smtp.gmail.com |
| `Smtp__Port` | Puerto SMTP | 587 |
| `Smtp__User` | Usuario SMTP | ...@gmail.com |
| `Smtp__Password` | Contraseña SMTP | ... |
| `MercadoPago__AccessToken` | Token de MercadoPago | TEST-... |
| `MercadoPago__PublicKey` | Public Key de MercadoPago | TEST-... |
| `MercadoPago__EsPrueba` | Modo prueba | true/false |
| `MercadoPago__NotificationUrl` | URL de webhook | https://.../api/pagos/webhook |
| `FrontendUrl` | URL del frontend | http://localhost:5173 |
| `AzureStorage__ConnectionString` | Connection string Azure Storage | DefaultEndpointsProtocol=... |

---

## 7. Orden de Implementación Recomendado

1. **Fase 1: Dockerización**
   - Crear Dockerfiles
   - Configurar docker-compose
   - Probar que todo funcione localmente en contenedores

2. **Fase 2: ngrok**
   - Configurar y probar tunnel
   - Verificar webhook de MercadoPago

3. **Fase 3: MercadoPago**
   - Integrar servicio de pago
   - Probar flujo completo (sandbox)
   - Configurar webhook

4. **Fase 4: Azure**
   - Desplegar infraestructura con Bicep
   - Configurar Key Vault
   - Desplegar contenedores o código
   - Configurar dominio personalizado
   - Configurar SSL

---

## 8. Consideraciones de Seguridad

1. **Nunca commitear credenciales**: Usar `.gitignore` y variables de entorno
2. **Rotación de secrets**: Cambiar claves JWT y tokens de MercadoPago periódicamente
3. **HTTPS everywhere**: Forzar HTTPS en producción
4. **Rate limiting**: Implementar en Azure o en código
5. **Logging seguro**: No registrar datos sensibles (contraseñas, tokens)
6. **SQL Injection**: El proyecto ya usa EF Core con parámetros, mantener así
7. **XSS**: React maneja esto automáticamente
8. **CORS**: Configurar apropiadamente para producción

---

## 9. Recursos Adicionales

- [Documentación MercadoPago](https://www.mercadopago.com.co/developers)
- [Azure App Service Documentation](https://docs.microsoft.com/azure/app-service/)
- [Docker para .NET](https://docs.microsoft.com/dotnet/docker/)
- [ngrok Documentation](https://ngrok.com/docs)
- [Azure Key Vault](https://docs.microsoft.com/azure/key-vault/)

---

*Documento generado para Pastisserie Deluxe - 2026*
