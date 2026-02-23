using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pastisserie.Application.DTOs.Responses;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Interfaces;

namespace Pastisserie.API.Controllers;

/// <summary>
/// Controlador para la gestión del carrito de compras
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly IProductRepository _productRepository;
    private readonly ILogger<CartController> _logger;

    // In-memory storage for cart items (in production, use a database or cache)
    private static readonly List<CartItemData> _cartItems = new();
    private static int _nextId = 1;

    public CartController(
        IProductRepository productRepository,
        ILogger<CartController> logger)
    {
        _productRepository = productRepository;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene el carrito del usuario actual
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(OperationResponse<CartResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OperationResponse<CartResponse>), StatusCodes.Status401Unauthorized)]
    public IActionResult GetCart()
    {
        try
        {
            var userId = GetUserId();
            var cartItems = _cartItems.Where(c => c.UserId == userId).ToList();
            
            var cartResponse = MapToCartResponse(userId, cartItems);
            
            return Ok(OperationResponse<CartResponse>.SuccessResult(cartResponse, "Carrito obtenido exitosamente"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener el carrito");
            return StatusCode(500, OperationResponse<CartResponse>.ErrorResult("Error al obtener el carrito"));
        }
    }

    /// <summary>
    /// Agrega un item al carrito
    /// </summary>
    [HttpPost("items")]
    [ProducesResponseType(typeof(OperationResponse<CartResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OperationResponse<CartResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(OperationResponse<CartResponse>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddToCart([FromBody] AddToCartRequest request)
    {
        try
        {
            if (request.ProductoId <= 0 || request.Cantidad <= 0)
            {
                return BadRequest(OperationResponse<CartResponse>.ErrorResult("Datos inválidos"));
            }

            var product = await _productRepository.GetByIdAsync(request.ProductoId);
            if (product == null)
            {
                return NotFound(OperationResponse<CartResponse>.ErrorResult("Producto no encontrado"));
            }

            var userId = GetUserId();

            // Check if item already exists in cart
            var existingItem = _cartItems.FirstOrDefault(c => 
                c.UserId == userId && 
                c.ProductId == request.ProductoId);

            if (existingItem != null)
            {
                // Update quantity
                existingItem.Quantity += request.Cantidad;
            }
            else
            {
                // Create new cart item
                var cartItem = new CartItemData
                {
                    Id = _nextId++,
                    UserId = userId,
                    ProductId = request.ProductoId,
                    ProductName = product.Name,
                    ProductPrice = product.Price,
                    Quantity = request.Cantidad,
                    ProductImageUrl = product.ImageUrl
                };
                _cartItems.Add(cartItem);
            }

            var cartItems = _cartItems.Where(c => c.UserId == userId).ToList();
            var cartResponse = MapToCartResponse(userId, cartItems);

            return Ok(OperationResponse<CartResponse>.SuccessResult(cartResponse, "Producto agregado al carrito"));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Operación inválida al agregar al carrito");
            return BadRequest(OperationResponse<CartResponse>.ErrorResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al agregar producto al carrito");
            return StatusCode(500, OperationResponse<CartResponse>.ErrorResult("Error al agregar el producto al carrito"));
        }
    }

    /// <summary>
    /// Actualiza la cantidad de un item en el carrito
    /// </summary>
    [HttpPut("items/{id}")]
    [ProducesResponseType(typeof(OperationResponse<CartResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OperationResponse<CartResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(OperationResponse<CartResponse>), StatusCodes.Status404NotFound)]
    public IActionResult UpdateCartItem(int id, [FromBody] UpdateCartItemRequest request)
    {
        try
        {
            var userId = GetUserId();
            var cartItem = _cartItems.FirstOrDefault(c => 
                c.Id == id && 
                c.UserId == userId);

            if (cartItem == null)
            {
                return NotFound(OperationResponse<CartResponse>.ErrorResult("Item no encontrado en el carrito"));
            }

            if (request.Cantidad <= 0)
            {
                // Remove item if quantity is 0 or less
                _cartItems.Remove(cartItem);
            }
            else
            {
                // Update quantity
                cartItem.Quantity = request.Cantidad;
            }

            var cartItems = _cartItems.Where(c => c.UserId == userId).ToList();
            var cartResponse = MapToCartResponse(userId, cartItems);

            return Ok(OperationResponse<CartResponse>.SuccessResult(cartResponse, "Carrito actualizado"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar item del carrito");
            return StatusCode(500, OperationResponse<CartResponse>.ErrorResult("Error al actualizar el carrito"));
        }
    }

    /// <summary>
    /// Elimina un item del carrito
    /// </summary>
    [HttpDelete("items/{id}")]
    [ProducesResponseType(typeof(OperationResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OperationResponse<string>), StatusCodes.Status404NotFound)]
    public IActionResult RemoveFromCart(int id)
    {
        try
        {
            var userId = GetUserId();
            var cartItem = _cartItems.FirstOrDefault(c => 
                c.Id == id && 
                c.UserId == userId);

            if (cartItem == null)
            {
                return NotFound(OperationResponse<string>.ErrorResult("Item no encontrado en el carrito"));
            }

            _cartItems.Remove(cartItem);

            return Ok(OperationResponse<string>.SuccessResult("Item eliminado del carrito", "Item eliminado exitosamente"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar item del carrito");
            return StatusCode(500, OperationResponse<string>.ErrorResult("Error al eliminar el item"));
        }
    }

    /// <summary>
    /// Vacía el carrito
    /// </summary>
    [HttpDelete("clear")]
    [ProducesResponseType(typeof(OperationResponse<string>), StatusCodes.Status200OK)]
    public IActionResult ClearCart()
    {
        try
        {
            var userId = GetUserId();
            var userCartItems = _cartItems.Where(c => c.UserId == userId).ToList();
            
            foreach (var item in userCartItems)
            {
                _cartItems.Remove(item);
            }

            return Ok(OperationResponse<string>.SuccessResult("Carrito vaciado", "Carrito vaciado exitosamente"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al vaciar el carrito");
            return StatusCode(500, OperationResponse<string>.ErrorResult("Error al vaciar el carrito"));
        }
    }

    private int GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value 
            ?? User.FindFirst("sub")?.Value;
        
        if (string.IsNullOrEmpty(userIdClaim))
        {
            // For testing purposes, return a default user ID
            return 1;
        }
        
        return int.Parse(userIdClaim);
    }

    private CartResponse MapToCartResponse(int userId, List<CartItemData> items)
    {
        var cartItems = items.Select(item => new CartItemResponse
        {
            Id = item.Id,
            ProductoId = item.ProductId,
            NombreProducto = item.ProductName,
            PrecioUnitario = item.ProductPrice,
            Cantidad = item.Quantity,
            Subtotal = item.ProductPrice * item.Quantity,
            ImagenUrl = item.ProductImageUrl
        }).ToList();

        return new CartResponse
        {
            Id = userId,
            UsuarioId = userId,
            Items = cartItems,
            Total = cartItems.Sum(i => i.Subtotal),
            TotalItems = cartItems.Sum(i => i.Cantidad)
        };
    }
}

/// <summary>
/// Request para agregar item al carrito
/// </summary>
public class AddToCartRequest
{
    public int ProductoId { get; set; }
    public int Cantidad { get; set; }
}

/// <summary>
/// Request para actualizar cantidad del carrito
/// </summary>
public class UpdateCartItemRequest
{
    public int Cantidad { get; set; }
}

/// <summary>
/// Internal cart item data class (not mapped to entity)
/// </summary>
public class CartItemData
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal ProductPrice { get; set; }
    public int Quantity { get; set; }
    public string? ProductImageUrl { get; set; }
}

/// <summary>
/// Response del carrito
/// </summary>
public class CartResponse
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public List<CartItemResponse> Items { get; set; } = new();
    public decimal Total { get; set; }
    public int TotalItems { get; set; }
}

/// <summary>
/// Response de item del carrito
/// </summary>
public class CartItemResponse
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public string NombreProducto { get; set; } = string.Empty;
    public decimal PrecioUnitario { get; set; }
    public int Cantidad { get; set; }
    public decimal Subtotal { get; set; }
    public string? ImagenUrl { get; set; }
}
