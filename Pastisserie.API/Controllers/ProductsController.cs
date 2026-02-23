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
/// Controlador para la gestión de productos
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _productRepository;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(
        IProductRepository productRepository,
        ILogger<ProductsController> logger)
    {
        _productRepository = productRepository;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene todos los productos activos
    /// </summary>
    /// <returns>Lista de productos activos</returns>
    /// <response code="200">Lista de productos</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProductResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var products = await _productRepository.GetActiveAsync();
            return Ok(products.Select(MapToProductResponse));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener productos");
            return StatusCode(500, new ProductOperationResponse
            {
                Success = false,
                Message = "Error al obtener los productos"
            });
        }
    }

    /// <summary>
    /// Obtiene un producto por su ID
    /// </summary>
    /// <param name="id">ID del producto</param>
    /// <returns>Producto encontrado</returns>
    /// <response code="200">Producto encontrado</response>
    /// <response code="404">Producto no encontrado</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProductOperationResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound(new ProductOperationResponse
                {
                    Success = false,
                    Message = "Producto no encontrado"
                });
            }

            return Ok(MapToProductResponse(product));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener producto {ProductId}", id);
            return StatusCode(500, new ProductOperationResponse
            {
                Success = false,
                Message = "Error al obtener el producto"
            });
        }
    }

    /// <summary>
    /// Obtiene productos por categoría
    /// </summary>
    /// <param name="categoryId">ID de la categoría</param>
    /// <returns>Lista de productos de la categoría</returns>
    /// <response code="200">Lista de productos</response>
    [HttpGet("category/{categoryId}")]
    [ProducesResponseType(typeof(IEnumerable<ProductResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByCategory(int categoryId)
    {
        try
        {
            var products = await _productRepository.GetByCategoryAsync(categoryId);
            return Ok(products.Select(MapToProductResponse));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener productos por categoría {CategoryId}", categoryId);
            return StatusCode(500, new ProductOperationResponse
            {
                Success = false,
                Message = "Error al obtener los productos"
            });
        }
    }

    /// <summary>
    /// Busca productos por término de búsqueda
    /// </summary>
    /// <param name="search">Término de búsqueda</param>
    /// <returns>Lista de productos que coinciden</returns>
    /// <response code="200">Lista de productos</response>
    [HttpGet("search")]
    [ProducesResponseType(typeof(IEnumerable<ProductResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search([FromQuery] string search)
    {
        try
        {
            var products = await _productRepository.SearchAsync(search);
            return Ok(products.Select(MapToProductResponse));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al buscar productos con término {SearchTerm}", search);
            return StatusCode(500, new ProductOperationResponse
            {
                Success = false,
                Message = "Error al buscar productos"
            });
        }
    }

    /// <summary>
    /// Crea un nuevo producto (solo administradores)
    /// </summary>
    /// <param name="request">Datos del producto</param>
    /// <returns>Producto creado</returns>
    /// <response code="201">Producto creado exitosamente</response>
    /// <response code="400">Datos inválidos</response>
    /// <response code="401">No autorizado</response>
    /// <response code="403">Forbidden - Solo administradores</response>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(ProductOperationResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProductOperationResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProductOperationResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProductOperationResponse), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create([FromBody] CreateProductRequest request)
    {
        try
        {
            // Verificar que el usuario sea administrador
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            if (userRole != UserRole.Administrador.ToString())
            {
                return StatusCode(403, new ProductOperationResponse
                {
                    Success = false,
                    Message = "Solo los administradores pueden crear productos"
                });
            }

            // Crear el producto usando el factory method del dominio
            var product = Domain.Entities.Product.Create(
                request.Name,
                request.Price,
                request.Stock,
                request.CategoryId,
                request.Description,
                request.ImageUrl,
                request.MaxPerOrder,
                request.WeightInGrams,
                request.AllergenInfo);

            // Guardar en la base de datos
            await _productRepository.AddAsync(product);

            _logger.LogInformation("Producto creado exitosamente: {ProductName}", request.Name);

            return CreatedAtAction(nameof(GetById), new { id = product.Id }, new ProductOperationResponse
            {
                Success = true,
                ProductId = product.Id,
                Message = "Producto creado exitosamente",
                Product = MapToProductResponse(product)
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear producto");
            return StatusCode(500, new ProductOperationResponse
            {
                Success = false,
                Message = "Error al crear el producto"
            });
        }
    }

    /// <summary>
    /// Actualiza un producto existente (solo administradores)
    /// </summary>
    /// <param name="id">ID del producto</param>
    /// <param name="request">Datos actualizados del producto</param>
    /// <returns>Producto actualizado</returns>
    /// <response code="200">Producto actualizado exitosamente</response>
    /// <response code="400">Datos inválidos</response>
    /// <response code="401">No autorizado</response>
    /// <response code="403">Forbidden - Solo administradores</response>
    /// <response code="404">Producto no encontrado</response>
    [HttpPut("{id}")]
    [Authorize]
    [ProducesResponseType(typeof(ProductOperationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProductOperationResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProductOperationResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProductOperationResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProductOperationResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductRequest request)
    {
        try
        {
            // Verificar que el usuario sea administrador
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            if (userRole != UserRole.Administrador.ToString())
            {
                return StatusCode(403, new ProductOperationResponse
                {
                    Success = false,
                    Message = "Solo los administradores pueden actualizar productos"
                });
            }

            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound(new ProductOperationResponse
                {
                    Success = false,
                    Message = "Producto no encontrado"
                });
            }

            // Actualizar el producto usando el método del dominio
            product.Update(
                request.Name,
                request.Price,
                request.Description,
                request.ImageUrl,
                request.MaxPerOrder,
                request.WeightInGrams,
                request.AllergenInfo);

            await _productRepository.UpdateAsync(product);

            _logger.LogInformation("Producto actualizado exitosamente: {ProductId}", id);

            return Ok(new ProductOperationResponse
            {
                Success = true,
                ProductId = product.Id,
                Message = "Producto actualizado exitosamente",
                Product = MapToProductResponse(product)
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar producto {ProductId}", id);
            return StatusCode(500, new ProductOperationResponse
            {
                Success = false,
                Message = "Error al actualizar el producto"
            });
        }
    }

    /// <summary>
    /// Actualiza el stock de un producto (solo administradores)
    /// </summary>
    /// <param name="id">ID del producto</param>
    /// <param name="request">Nueva cantidad de stock</param>
    /// <returns>Producto actualizado</returns>
    /// <response code="200">Stock actualizado exitosamente</response>
    /// <response code="400">Cantidad inválida</response>
    /// <response code="401">No autorizado</response>
    /// <response code="403">Forbidden - Solo administradores</response>
    /// <response code="404">Producto no encontrado</response>
    [HttpPatch("{id}/stock")]
    [Authorize]
    [ProducesResponseType(typeof(ProductOperationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProductOperationResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProductOperationResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProductOperationResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProductOperationResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStock(int id, [FromBody] UpdateProductStockRequest request)
    {
        try
        {
            // Verificar que el usuario sea administrador
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            if (userRole != UserRole.Administrador.ToString())
            {
                return StatusCode(403, new ProductOperationResponse
                {
                    Success = false,
                    Message = "Solo los administradores pueden actualizar el stock"
                });
            }

            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound(new ProductOperationResponse
                {
                    Success = false,
                    Message = "Producto no encontrado"
                });
            }

            // Actualizar el stock
            product.AddStock(request.Quantity);
            await _productRepository.UpdateAsync(product);

            _logger.LogInformation("Stock actualizado para producto {ProductId}: {Quantity}", id, request.Quantity);

            return Ok(new ProductOperationResponse
            {
                Success = true,
                ProductId = product.Id,
                Message = "Stock actualizado exitosamente",
                Product = MapToProductResponse(product)
            });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Error de stock al actualizar producto {ProductId}", id);
            return BadRequest(new ProductOperationResponse
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar stock del producto {ProductId}", id);
            return StatusCode(500, new ProductOperationResponse
            {
                Success = false,
                Message = "Error al actualizar el stock"
            });
        }
    }

    /// <summary>
    /// Activa o desactiva un producto (solo administradores)
    /// </summary>
    /// <param name="id">ID del producto</param>
    /// <param name="active">Estado activo</param>
    /// <returns>Producto actualizado</returns>
    /// <response code="200">Estado actualizado exitosamente</response>
    /// <response code="401">No autorizado</response>
    /// <response code="403">Forbidden - Solo administradores</response>
    /// <response code="404">Producto no encontrado</response>
    [HttpPatch("{id}/status")]
    [Authorize]
    [ProducesResponseType(typeof(ProductOperationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProductOperationResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProductOperationResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProductOperationResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus(int id, [FromQuery] bool active)
    {
        try
        {
            // Verificar que el usuario sea administrador
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            if (userRole != UserRole.Administrador.ToString())
            {
                return StatusCode(403, new ProductOperationResponse
                {
                    Success = false,
                    Message = "Solo los administradores pueden cambiar el estado del producto"
                });
            }

            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound(new ProductOperationResponse
                {
                    Success = false,
                    Message = "Producto no encontrado"
                });
            }

            // Actualizar el estado
            if (active)
                product.Activate();
            else
                product.Deactivate();

            await _productRepository.UpdateAsync(product);

            _logger.LogInformation("Estado actualizado para producto {ProductId}: {IsActive}", id, active);

            return Ok(new ProductOperationResponse
            {
                Success = true,
                ProductId = product.Id,
                Message = active ? "Producto activado exitosamente" : "Producto desactivado exitosamente",
                Product = MapToProductResponse(product)
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar estado del producto {ProductId}", id);
            return StatusCode(500, new ProductOperationResponse
            {
                Success = false,
                Message = "Error al actualizar el estado del producto"
            });
        }
    }

    /// <summary>
    /// Elimina un producto (solo administradores)
    /// </summary>
    /// <param name="id">ID del producto</param>
    /// <returns>Resultado de la eliminación</returns>
    /// <response code="200">Producto eliminado exitosamente</response>
    /// <response code="401">No autorizado</response>
    /// <response code="403">Forbidden - Solo administradores</response>
    /// <response code="404">Producto no encontrado</response>
    [HttpDelete("{id}")]
    [Authorize]
    [ProducesResponseType(typeof(ProductOperationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProductOperationResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProductOperationResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProductOperationResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            // Verificar que el usuario sea administrador
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            if (userRole != UserRole.Administrador.ToString())
            {
                return StatusCode(403, new ProductOperationResponse
                {
                    Success = false,
                    Message = "Solo los administradores pueden eliminar productos"
                });
            }

            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound(new ProductOperationResponse
                {
                    Success = false,
                    Message = "Producto no encontrado"
                });
            }

            // Desactivar en lugar de eliminar (soft delete)
            product.Deactivate();
            await _productRepository.UpdateAsync(product);

            _logger.LogInformation("Producto desactivado exitosamente: {ProductId}", id);

            return Ok(new ProductOperationResponse
            {
                Success = true,
                ProductId = id,
                Message = "Producto eliminado exitosamente"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar producto {ProductId}", id);
            return StatusCode(500, new ProductOperationResponse
            {
                Success = false,
                Message = "Error al eliminar el producto"
            });
        }
    }

    private static ProductResponse MapToProductResponse(Domain.Entities.Product product)
    {
        return new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            AvailableStock = product.GetAvailableStock(),
            ImageUrl = product.ImageUrl,
            CategoryId = product.CategoryId,
            CategoryName = product.Category?.Name,
            IsActive = product.IsActive,
            MaxPerOrder = product.MaxPerOrder,
            WeightInGrams = product.WeightInGrams,
            AllergenInfo = product.AllergenInfo,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }
}
