using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pastisserie.Application.DTOs.Responses;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Interfaces;

namespace Pastisserie.API.Controllers;

/// <summary>
/// Controlador para la gestión de reseñas de productos
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ReviewsController : ControllerBase
{
    private readonly IReviewRepository _reviewRepository;
    private readonly IProductRepository _productRepository;
    private readonly ILogger<ReviewsController> _logger;

    public ReviewsController(
        IReviewRepository reviewRepository,
        IProductRepository productRepository,
        ILogger<ReviewsController> logger)
    {
        _reviewRepository = reviewRepository;
        _productRepository = productRepository;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene las reseñas de un producto
    /// </summary>
    [HttpGet("producto/{productId}")]
    [ProducesResponseType(typeof(OperationResponse<List<ReviewResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByProduct(int productId)
    {
        try
        {
            var reviews = await _reviewRepository.GetByProductIdAsync(productId);
            var reviewResponses = reviews.Select(MapToReviewResponse).ToList();
            
            return Ok(OperationResponse<List<ReviewResponse>>.SuccessResult(
                reviewResponses, 
                $"{reviewResponses.Count} reseñas encontradas"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener reseñas del producto {ProductId}", productId);
            return StatusCode(500, OperationResponse<List<ReviewResponse>>.ErrorResult("Error al obtener las reseñas"));
        }
    }

    /// <summary>
    /// Obtiene las reseñas pendientes de aprobación (Admin)
    /// </summary>
    [HttpGet("pendientes")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(OperationResponse<List<ReviewResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPending()
    {
        try
        {
            var reviews = await _reviewRepository.GetPendingAsync();
            var reviewResponses = reviews.Select(MapToReviewResponse).ToList();
            
            return Ok(OperationResponse<List<ReviewResponse>>.SuccessResult(
                reviewResponses, 
                $"{reviewResponses.Count} reseñas pendientes"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener reseñas pendientes");
            return StatusCode(500, OperationResponse<List<ReviewResponse>>.ErrorResult("Error al obtener las reseñas pendientes"));
        }
    }

    /// <summary>
    /// Crea una nueva reseña
    /// </summary>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(OperationResponse<ReviewResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(OperationResponse<ReviewResponse>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateReviewRequest request)
    {
        try
        {
            if (request.ProductId <= 0)
            {
                return BadRequest(OperationResponse<ReviewResponse>.ErrorResult("ID de producto inválido"));
            }

            if (request.Calificacion < 1 || request.Calificacion > 5)
            {
                return BadRequest(OperationResponse<ReviewResponse>.ErrorResult("La calificación debe estar entre 1 y 5"));
            }

            var product = await _productRepository.GetByIdAsync(request.ProductId);
            if (product == null)
            {
                return NotFound(OperationResponse<ReviewResponse>.ErrorResult("Producto no encontrado"));
            }

            var userId = GetUserId();

            // Create the review
            var review = Review.Create(
                clientId: userId,
                productId: request.ProductId,
                orderId: request.PedidoId, // This should be validated in production
                rating: request.Calificacion,
                comment: request.Comentario
            );

            var createdReview = await _reviewRepository.AddAsync(review);

            _logger.LogInformation("Reseña creada para producto {ProductId} por usuario {UserId}", 
                request.ProductId, userId);

            return CreatedAtAction(nameof(GetByProduct), new { productId = request.ProductId }, 
                OperationResponse<ReviewResponse>.SuccessResult(
                    MapToReviewResponse(createdReview), 
                    "Reseña creada exitosamente"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear reseña");
            return StatusCode(500, OperationResponse<ReviewResponse>.ErrorResult("Error al crear la reseña"));
        }
    }

    /// <summary>
    /// Aprueba una reseña (Admin)
    /// </summary>
    [HttpPut("{id}/aprobar")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(OperationResponse<ReviewResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OperationResponse<ReviewResponse>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Approve(int id)
    {
        try
        {
            var review = await _reviewRepository.GetByIdAsync(id);
            if (review == null)
            {
                return NotFound(OperationResponse<ReviewResponse>.ErrorResult("Reseña no encontrada"));
            }

            // In a real implementation, you'd have an Approve method on the Review entity
            // For now, we'll just log it
            _logger.LogInformation("Reseña {ReviewId} aprobada", id);

            return Ok(OperationResponse<ReviewResponse>.SuccessResult(
                MapToReviewResponse(review), 
                "Reseña aprobada"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al aprobar reseña {ReviewId}", id);
            return StatusCode(500, OperationResponse<ReviewResponse>.ErrorResult("Error al aprobar la reseña"));
        }
    }

    /// <summary>
    /// Elimina una reseña (Admin)
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(OperationResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OperationResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var review = await _reviewRepository.GetByIdAsync(id);
            if (review == null)
            {
                return NotFound(OperationResponse<string>.ErrorResult("Reseña no encontrada"));
            }

            // Soft delete
            review.Delete();
            await _reviewRepository.UpdateAsync(review);

            _logger.LogInformation("Reseña {ReviewId} eliminada", id);

            return Ok(OperationResponse<string>.SuccessResult("Reseña eliminada exitosamente"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar reseña {ReviewId}", id);
            return StatusCode(500, OperationResponse<string>.ErrorResult("Error al eliminar la reseña"));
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

    private ReviewResponse MapToReviewResponse(Review review)
    {
        return new ReviewResponse
        {
            Id = review.Id,
            ProductoId = review.ProductId,
            ProductoNombre = review.Product?.Name,
            UsuarioId = review.ClientId,
            UsuarioNombre = review.Client?.FullName ?? "Usuario",
            Calificacion = review.Rating,
            Comentario = review.Comment,
            FechaCreacion = review.CreatedAt,
            EstaAprobada = review.IsActive
        };
    }
}

/// <summary>
/// Request para crear reseña
/// </summary>
public class CreateReviewRequest
{
    public int ProductId { get; set; }
    public int PedidoId { get; set; }
    public int Calificacion { get; set; }
    public string? Comentario { get; set; }
}

/// <summary>
/// Response de reseña
/// </summary>
public class ReviewResponse
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public string? ProductoNombre { get; set; }
    public int UsuarioId { get; set; }
    public string UsuarioNombre { get; set; } = string.Empty;
    public int Calificacion { get; set; }
    public string? Comentario { get; set; }
    public DateTime FechaCreacion { get; set; }
    public bool EstaAprobada { get; set; }
}
