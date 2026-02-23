using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pastisserie.Application.DTOs.Responses;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Interfaces;

namespace Pastisserie.API.Controllers;

/// <summary>
/// Controlador para la gestión de promociones
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PromotionsController : ControllerBase
{
    private readonly IPromotionRepository _promotionRepository;
    private readonly IProductRepository _productRepository;
    private readonly ILogger<PromotionsController> _logger;

    public PromotionsController(
        IPromotionRepository promotionRepository,
        IProductRepository productRepository,
        ILogger<PromotionsController> logger)
    {
        _promotionRepository = promotionRepository;
        _productRepository = productRepository;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene todas las promociones activas
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(OperationResponse<List<PromotionResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetActive()
    {
        try
        {
            var promotions = await _promotionRepository.GetActiveAsync();
            var promotionResponses = promotions.Select(MapToPromotionResponse).ToList();
            
            return Ok(OperationResponse<List<PromotionResponse>>.SuccessResult(
                promotionResponses, 
                $"{promotionResponses.Count} promociones activas"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener promociones");
            return StatusCode(500, OperationResponse<List<PromotionResponse>>.ErrorResult("Error al obtener las promociones"));
        }
    }

    /// <summary>
    /// Obtiene una promoción por su ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(OperationResponse<PromotionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OperationResponse<PromotionResponse>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var promotion = await _promotionRepository.GetByIdAsync(id);
            if (promotion == null)
            {
                return NotFound(OperationResponse<PromotionResponse>.ErrorResult("Promoción no encontrada"));
            }

            return Ok(OperationResponse<PromotionResponse>.SuccessResult(MapToPromotionResponse(promotion)));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener promoción {PromotionId}", id);
            return StatusCode(500, OperationResponse<PromotionResponse>.ErrorResult("Error al obtener la promoción"));
        }
    }

    /// <summary>
    /// Crea una nueva promoción (Admin)
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(OperationResponse<PromotionResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(OperationResponse<PromotionResponse>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreatePromotionRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Nombre))
            {
                return BadRequest(OperationResponse<PromotionResponse>.ErrorResult("El nombre de la promoción es requerido"));
            }

            if (request.ProductId <= 0)
            {
                return BadRequest(OperationResponse<PromotionResponse>.ErrorResult("ID de producto inválido"));
            }

            var product = await _productRepository.GetByIdAsync(request.ProductId);
            if (product == null)
            {
                return NotFound(OperationResponse<PromotionResponse>.ErrorResult("Producto no encontrado"));
            }

            var promotion = Promotion.Create(
                name: request.Nombre,
                productId: request.ProductId,
                discountPercentage: request.PorcentajeDescuento,
                startDate: request.FechaInicio,
                endDate: request.FechaFin,
                specialPrice: request.PrecioEspecial,
                maxPurchasesPerUser: request.MaxComprasPorUsuario,
                limitedStock: request.StockLimitado,
                description: request.Descripcion
            );

            var createdPromotion = await _promotionRepository.AddAsync(promotion);

            _logger.LogInformation("Promoción {PromotionName} creada para producto {ProductId}", 
                createdPromotion.Name, request.ProductId);

            return CreatedAtAction(nameof(GetById), new { id = createdPromotion.Id }, 
                OperationResponse<PromotionResponse>.SuccessResult(
                    MapToPromotionResponse(createdPromotion), 
                    "Promoción creada exitosamente"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear promoción");
            return StatusCode(500, OperationResponse<PromotionResponse>.ErrorResult("Error al crear la promoción"));
        }
    }

    /// <summary>
    /// Actualiza una promoción (Admin)
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(OperationResponse<PromotionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OperationResponse<PromotionResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(OperationResponse<PromotionResponse>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePromotionRequest request)
    {
        try
        {
            var promotion = await _promotionRepository.GetByIdAsync(id);
            if (promotion == null)
            {
                return NotFound(OperationResponse<PromotionResponse>.ErrorResult("Promoción no encontrada"));
            }

            // Update promotion properties
            if (!string.IsNullOrWhiteSpace(request.Nombre))
            {
                var nameProperty = typeof(Promotion).GetProperty("Name");
                nameProperty?.SetValue(promotion, request.Nombre);
            }

            if (request.PorcentajeDescuento.HasValue)
            {
                var discountProperty = typeof(Promotion).GetProperty("DiscountPercentage");
                discountProperty?.SetValue(promotion, request.PorcentajeDescuento.Value);
            }

            if (request.FechaFin.HasValue)
            {
                var endDateProperty = typeof(Promotion).GetProperty("EndDate");
                endDateProperty?.SetValue(promotion, request.FechaFin);
            }

            if (request.StockLimitado.HasValue)
            {
                var stockProperty = typeof(Promotion).GetProperty("LimitedStock");
                stockProperty?.SetValue(promotion, request.StockLimitado);
            }

            await _promotionRepository.UpdateAsync(promotion);

            _logger.LogInformation("Promoción {PromotionId} actualizada", id);

            return Ok(OperationResponse<PromotionResponse>.SuccessResult(
                MapToPromotionResponse(promotion), 
                "Promoción actualizada exitosamente"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar promoción {PromotionId}", id);
            return StatusCode(500, OperationResponse<PromotionResponse>.ErrorResult("Error al actualizar la promoción"));
        }
    }

    /// <summary>
    /// Elimina una promoción (Admin)
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(OperationResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OperationResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var promotion = await _promotionRepository.GetByIdAsync(id);
            if (promotion == null)
            {
                return NotFound(OperationResponse<string>.ErrorResult("Promoción no encontrada"));
            }

            // Soft delete - deactivate
            promotion.Deactivate();
            await _promotionRepository.UpdateAsync(promotion);

            _logger.LogInformation("Promoción {PromotionId} eliminada (desactivada)", id);

            return Ok(OperationResponse<string>.SuccessResult("Promoción eliminada exitosamente"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar promoción {PromotionId}", id);
            return StatusCode(500, OperationResponse<string>.ErrorResult("Error al eliminar la promoción"));
        }
    }

    private PromotionResponse MapToPromotionResponse(Promotion promotion)
    {
        return new PromotionResponse
        {
            Id = promotion.Id,
            Nombre = promotion.Name,
            Descripcion = promotion.Description,
            ProductoId = promotion.ProductId,
            ProductoNombre = promotion.Product?.Name,
            PorcentajeDescuento = promotion.DiscountPercentage,
            PrecioEspecial = promotion.SpecialPrice,
            FechaInicio = promotion.StartDate,
            FechaFin = promotion.EndDate,
            MaxComprasPorUsuario = promotion.MaxPurchasesPerUser,
            StockLimitado = promotion.LimitedStock,
            StockUsado = promotion.UsedStock,
            EstaActiva = promotion.IsActive,
            FechaCreacion = promotion.CreatedAt,
            PrecioOriginal = promotion.Product?.Price ?? 0,
            PrecioConDescuento = promotion.IsValid() ? promotion.CalculateDiscountedPrice(promotion.Product?.Price ?? 0) : 0
        };
    }
}

/// <summary>
/// Request para crear promoción
/// </summary>
public class CreatePromotionRequest
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int ProductId { get; set; }
    public decimal PorcentajeDescuento { get; set; }
    public decimal? PrecioEspecial { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }
    public int MaxComprasPorUsuario { get; set; }
    public int? StockLimitado { get; set; }
}

/// <summary>
/// Request para actualizar promoción
/// </summary>
public class UpdatePromotionRequest
{
    public string? Nombre { get; set; }
    public string? Descripcion { get; set; }
    public decimal? PorcentajeDescuento { get; set; }
    public decimal? PrecioEspecial { get; set; }
    public DateTime? FechaFin { get; set; }
    public int? StockLimitado { get; set; }
    public bool? EstaActiva { get; set; }
}

/// <summary>
/// Response de promoción
/// </summary>
public class PromotionResponse
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int ProductoId { get; set; }
    public string? ProductoNombre { get; set; }
    public decimal PorcentajeDescuento { get; set; }
    public decimal? PrecioEspecial { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }
    public int MaxComprasPorUsuario { get; set; }
    public int? StockLimitado { get; set; }
    public int StockUsado { get; set; }
    public bool EstaActiva { get; set; }
    public DateTime FechaCreacion { get; set; }
    public decimal PrecioOriginal { get; set; }
    public decimal PrecioConDescuento { get; set; }
}
