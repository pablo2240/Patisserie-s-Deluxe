using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pastisserie.Application.DTOs.Requests;
using Pastisserie.Application.DTOs.Responses;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Interfaces;

namespace Pastisserie.API.Controllers;

/// <summary>
/// Controlador para la gestión de categorías de productos
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly ILogger<CategoriesController> _logger;

    public CategoriesController(
        ICategoryRepository categoryRepository,
        ILogger<CategoriesController> logger)
    {
        _categoryRepository = categoryRepository;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene todas las categorías
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(OperationResponse<List<CategoryResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var categories = await _categoryRepository.GetAllAsync();
            var categoryResponses = categories.Select(MapToCategoryResponse).ToList();
            
            return Ok(OperationResponse<List<CategoryResponse>>.SuccessResult(
                categoryResponses, 
                $"{categoryResponses.Count} categorías encontradas"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener categorías");
            return StatusCode(500, OperationResponse<List<CategoryResponse>>.ErrorResult("Error al obtener las categorías"));
        }
    }

    /// <summary>
    /// Obtiene una categoría por su ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(OperationResponse<CategoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OperationResponse<CategoryResponse>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound(OperationResponse<CategoryResponse>.ErrorResult("Categoría no encontrada"));
            }

            return Ok(OperationResponse<CategoryResponse>.SuccessResult(MapToCategoryResponse(category)));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener categoría {CategoryId}", id);
            return StatusCode(500, OperationResponse<CategoryResponse>.ErrorResult("Error al obtener la categoría"));
        }
    }

    /// <summary>
    /// Crea una nueva categoría (Admin)
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(OperationResponse<CategoryResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(OperationResponse<CategoryResponse>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateCategoryRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Nombre))
            {
                return BadRequest(OperationResponse<CategoryResponse>.ErrorResult("El nombre de la categoría es requerido"));
            }

            var category = Category.Create(
                name: request.Nombre,
                description: request.Descripcion,
                imageUrl: request.ImagenUrl,
                displayOrder: request.OrdenDisplay
            );

            var createdCategory = await _categoryRepository.AddAsync(category);

            _logger.LogInformation("Categoría {CategoryName} creada con ID {CategoryId}", 
                createdCategory.Name, createdCategory.Id);

            return CreatedAtAction(nameof(GetById), new { id = createdCategory.Id }, 
                OperationResponse<CategoryResponse>.SuccessResult(
                    MapToCategoryResponse(createdCategory), 
                    "Categoría creada exitosamente"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear categoría");
            return StatusCode(500, OperationResponse<CategoryResponse>.ErrorResult("Error al crear la categoría"));
        }
    }

    /// <summary>
    /// Actualiza una categoría (Admin)
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(OperationResponse<CategoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OperationResponse<CategoryResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(OperationResponse<CategoryResponse>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryRequest request)
    {
        try
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound(OperationResponse<CategoryResponse>.ErrorResult("Categoría no encontrada"));
            }

            if (string.IsNullOrWhiteSpace(request.Nombre))
            {
                return BadRequest(OperationResponse<CategoryResponse>.ErrorResult("El nombre de la categoría es requerido"));
            }

            category.Update(
                name: request.Nombre,
                description: request.Descripcion,
                imageUrl: request.ImagenUrl,
                displayOrder: request.OrdenDisplay
            );

            await _categoryRepository.UpdateAsync(category);

            _logger.LogInformation("Categoría {CategoryId} actualizada", id);

            return Ok(OperationResponse<CategoryResponse>.SuccessResult(
                MapToCategoryResponse(category), 
                "Categoría actualizada exitosamente"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar categoría {CategoryId}", id);
            return StatusCode(500, OperationResponse<CategoryResponse>.ErrorResult("Error al actualizar la categoría"));
        }
    }

    /// <summary>
    /// Elimina una categoría (Admin)
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(OperationResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OperationResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound(OperationResponse<string>.ErrorResult("Categoría no encontrada"));
            }

            // Soft delete - deactivate instead of deleting
            category.Deactivate();
            await _categoryRepository.UpdateAsync(category);

            _logger.LogInformation("Categoría {CategoryId} eliminada (desactivada)", id);

            return Ok(OperationResponse<string>.SuccessResult("Categoría eliminada exitosamente"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar categoría {CategoryId}", id);
            return StatusCode(500, OperationResponse<string>.ErrorResult("Error al eliminar la categoría"));
        }
    }

    private CategoryResponse MapToCategoryResponse(Category category)
    {
        return new CategoryResponse
        {
            Id = category.Id,
            Nombre = category.Name,
            Descripcion = category.Description,
            ImagenUrl = category.ImageUrl,
            OrdenDisplay = category.DisplayOrder,
            EstaActiva = category.IsActive,
            FechaCreacion = category.CreatedAt,
            FechaActualizacion = category.UpdatedAt,
            CantidadProductos = category.ProductCount
        };
    }
}

/// <summary>
/// Request para crear categoría
/// </summary>
public class CreateCategoryRequest
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public string? ImagenUrl { get; set; }
    public int OrdenDisplay { get; set; }
}

/// <summary>
/// Request para actualizar categoría
/// </summary>
public class UpdateCategoryRequest
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public string? ImagenUrl { get; set; }
    public int OrdenDisplay { get; set; }
}

/// <summary>
/// Response de categoría
/// </summary>
public class CategoryResponse
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public string? ImagenUrl { get; set; }
    public int OrdenDisplay { get; set; }
    public bool EstaActiva { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaActualizacion { get; set; }
    public int CantidadProductos { get; set; }
}
