using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pastisserie.Application.DTOs.Requests;
using Pastisserie.Application.DTOs.Responses;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Enums;
using Pastisserie.Domain.Interfaces;

namespace Pastisserie.API.Controllers;

/// <summary>
/// Controlador para la gestión de pedidos
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUserRepository _userRepository;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        IUserRepository userRepository,
        ILogger<OrdersController> logger)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _userRepository = userRepository;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene todos los pedidos (Admin)
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(OperationResponse<List<OrderResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllOrders()
    {
        try
        {
            var orders = await _orderRepository.GetAllAsync();
            var orderResponses = orders.Select(MapToOrderResponse).ToList();
            
            return Ok(OperationResponse<List<OrderResponse>>.SuccessResult(
                orderResponses, 
                $"{orderResponses.Count} pedidos encontrados"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener todos los pedidos");
            return StatusCode(500, OperationResponse<List<OrderResponse>>.ErrorResult("Error al obtener los pedidos"));
        }
    }

    /// <summary>
    /// Obtiene los pedidos del cliente actual
    /// </summary>
    [HttpGet("mis-pedidos")]
    [ProducesResponseType(typeof(OperationResponse<List<OrderResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyOrders()
    {
        try
        {
            var userId = GetUserId();
            var orders = await _orderRepository.GetByClientIdAsync(userId);
            var orderResponses = orders.Select(MapToOrderResponse).ToList();
            
            return Ok(OperationResponse<List<OrderResponse>>.SuccessResult(
                orderResponses, 
                $"{orderResponses.Count} pedidos encontrados"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener los pedidos del cliente");
            return StatusCode(500, OperationResponse<List<OrderResponse>>.ErrorResult("Error al obtener los pedidos"));
        }
    }

    /// <summary>
    /// Obtiene un pedido por su ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(OperationResponse<OrderResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OperationResponse<OrderResponse>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var order = await _orderRepository.GetByIdWithItemsAsync(id);
            if (order == null)
            {
                return NotFound(OperationResponse<OrderResponse>.ErrorResult("Pedido no encontrado"));
            }

            // Check if user has access to this order
            var userId = GetUserId();
            var userRole = GetUserRole();
            if (order.ClienteId != userId && userRole != UserRole.Administrador)
            {
                return Forbid();
            }

            return Ok(OperationResponse<OrderResponse>.SuccessResult(MapToOrderResponse(order)));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener pedido {OrderId}", id);
            return StatusCode(500, OperationResponse<OrderResponse>.ErrorResult("Error al obtener el pedido"));
        }
    }

    /// <summary>
    /// Crea un nuevo pedido (checkout)
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(OperationResponse<OrderResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(OperationResponse<OrderResponse>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderFromCartRequest request)
    {
        try
        {
            var userId = GetUserId();
            var user = await _userRepository.GetByIdAsync(userId);
            
            if (user == null)
            {
                return NotFound(OperationResponse<OrderResponse>.ErrorResult("Usuario no encontrado"));
            }

            // Calculate subtotal from products
            decimal subtotal = 0;
            var orderItems = new List<OrderItem>();
            
            foreach (var item in request.Items)
            {
                var product = await _productRepository.GetByIdAsync(item.ProductId);
                if (product == null)
                {
                    return BadRequest(OperationResponse<OrderResponse>.ErrorResult($"Producto {item.ProductId} no encontrado"));
                }

                // Create order item using factory method - will be added after order is created
                subtotal += product.Price * item.Cantidad;
            }

            // Calculate shipping cost based on distance (simple formula)
            decimal shippingCost = request.DistanceKm <= 2 ? 2000 : (request.DistanceKm * 1000);

            var order = Order.Create(
                clienteId: userId,
                subtotal: subtotal,
                shippingCost: shippingCost,
                distanceKm: request.DistanceKm,
                deliveryAddress: request.DireccionEnvio,
                clientPhone: request.Telefono,
                notes: request.Notas
            );

            // Add items to order
            foreach (var item in request.Items)
            {
                var product = await _productRepository.GetByIdAsync(item.ProductId);
                if (product != null)
                {
                    var orderItem = OrderItem.Create(order.Id, product, item.Cantidad);
                    order.AddItem(orderItem);
                }
            }

            var createdOrder = await _orderRepository.AddAsync(order);

            _logger.LogInformation("Pedido {OrderCode} creado por usuario {UserId}", 
                createdOrder.OrderCode, userId);

            return CreatedAtAction(nameof(GetById), new { id = createdOrder.Id }, 
                OperationResponse<OrderResponse>.SuccessResult(
                    MapToOrderResponse(createdOrder), 
                    "Pedido creado exitosamente"));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Error de validación al crear pedido");
            return BadRequest(OperationResponse<OrderResponse>.ErrorResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear pedido");
            return StatusCode(500, OperationResponse<OrderResponse>.ErrorResult("Error al crear el pedido"));
        }
    }

    /// <summary>
    /// Actualiza el estado de un pedido (Admin)
    /// </summary>
    [HttpPut("{id}/estado")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(OperationResponse<OrderResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OperationResponse<OrderResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(OperationResponse<OrderResponse>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateStatusRequest request)
    {
        try
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null)
            {
                return NotFound(OperationResponse<OrderResponse>.ErrorResult("Pedido no encontrado"));
            }

            // Parse the status
            if (!Enum.TryParse<OrderStatus>(request.Estado, true, out var newStatus))
            {
                return BadRequest(OperationResponse<OrderResponse>.ErrorResult("Estado inválido"));
            }

            // Apply status change based on the new status
            switch (newStatus)
            {
                case OrderStatus.Pagado:
                    order.ConfirmPayment();
                    break;
                case OrderStatus.Cancelado:
                    order.Cancel("Cancelado por administrador");
                    break;
                case OrderStatus.EnPreparacion:
                    order.StartPreparation();
                    break;
                case OrderStatus.ListoParaEntrega:
                    order.MarkAsReadyForDelivery();
                    break;
                case OrderStatus.Entregado:
                    order.MarkAsDelivered();
                    break;
                default:
                    return BadRequest(OperationResponse<OrderResponse>.ErrorResult($"No se puede cambiar directamente al estado {request.Estado}"));
            }

            await _orderRepository.UpdateAsync(order);

            _logger.LogInformation("Pedido {OrderId} actualizado al estado {Status}", id, newStatus);

            return Ok(OperationResponse<OrderResponse>.SuccessResult(
                MapToOrderResponse(order), 
                "Estado actualizado exitosamente"));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Error de validación al actualizar estado");
            return BadRequest(OperationResponse<OrderResponse>.ErrorResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar estado del pedido {OrderId}", id);
            return StatusCode(500, OperationResponse<OrderResponse>.ErrorResult("Error al actualizar el estado"));
        }
    }

    /// <summary>
    /// Cancela un pedido
    /// </summary>
    [HttpPost("{id}/cancelar")]
    [ProducesResponseType(typeof(OperationResponse<OrderResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OperationResponse<OrderResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(OperationResponse<OrderResponse>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CancelOrder(int id, [FromBody] CancelOrderRequest? request = null)
    {
        try
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null)
            {
                return NotFound(OperationResponse<OrderResponse>.ErrorResult("Pedido no encontrado"));
            }

            // Check if user has access to cancel this order
            var userId = GetUserId();
            var userRole = GetUserRole();
            if (order.ClienteId != userId && userRole != UserRole.Administrador)
            {
                return Forbid();
            }

            var reason = request?.Razon ?? "Cancelado por el usuario";
            order.Cancel(reason);

            await _orderRepository.UpdateAsync(order);

            _logger.LogInformation("Pedido {OrderId} cancelado", id);

            return Ok(OperationResponse<OrderResponse>.SuccessResult(
                MapToOrderResponse(order), 
                "Pedido cancelado exitosamente"));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Error al cancelar pedido");
            return BadRequest(OperationResponse<OrderResponse>.ErrorResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al cancelar pedido {OrderId}", id);
            return StatusCode(500, OperationResponse<OrderResponse>.ErrorResult("Error al cancelar el pedido"));
        }
    }

    private int GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
            ?? User.FindFirst("sub")?.Value;
        
        if (string.IsNullOrEmpty(userIdClaim))
        {
            return 1;
        }
        
        return int.Parse(userIdClaim);
    }

    private UserRole GetUserRole()
    {
        var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;
        if (string.IsNullOrEmpty(roleClaim))
        {
            return UserRole.Cliente;
        }
        
        return Enum.TryParse<UserRole>(roleClaim, true, out var role) ? role : UserRole.Cliente;
    }

    private OrderResponse MapToOrderResponse(Order order)
    {
        return new OrderResponse
        {
            Id = order.Id,
            OrderCode = order.OrderCode,
            ClienteId = order.ClienteId,
            ClienteName = order.Cliente?.FullName,
            DomiciliarioId = order.DomiciliarioId,
            DomiciliarioName = order.Domiciliario?.FullName,
            Status = order.Status,
            StatusDescription = order.Status.ToString(),
            Subtotal = order.Subtotal,
            ShippingCost = order.ShippingCost,
            Total = order.Total,
            DistanceKm = order.DistanceKm,
            DeliveryAddress = order.DeliveryAddress,
            ClientPhone = order.ClientPhone,
            TransactionId = order.TransactionId,
            PaymentUrl = order.PaymentUrl,
            Notes = order.Notes,
            Items = order.Items.Select(i => new OrderItemResponse
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                ProductImageUrl = i.Product?.ImageUrl,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                Subtotal = i.TotalPrice
            }).ToList(),
            CreatedAt = order.CreatedAt,
            UpdatedAt = order.UpdatedAt
        };
    }
}

/// <summary>
/// Request para crear pedido desde el carrito
/// </summary>
public class CreateOrderFromCartRequest
{
    public string DireccionEnvio { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string? MetodoPago { get; set; }
    public decimal DistanceKm { get; set; } = 1;
    public string? Notas { get; set; }
    public List<CreateOrderItemRequest> Items { get; set; } = new();
}

/// <summary>
/// Request para crear item de pedido
/// </summary>
public class CreateOrderItemRequest
{
    public int ProductId { get; set; }
    public int Cantidad { get; set; }
}

/// <summary>
/// Request para actualizar estado
/// </summary>
public class UpdateStatusRequest
{
    public string Estado { get; set; } = string.Empty;
}

/// <summary>
/// Request para cancelar pedido
/// </summary>
public class CancelOrderRequest
{
    public string? Razon { get; set; }
}
