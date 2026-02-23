using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pastisserie.Application.DTOs.Responses;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Enums;
using Pastisserie.Domain.Interfaces;

namespace Pastisserie.API.Controllers;

/// <summary>
/// Controlador para las estadísticas del dashboard administrativo
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Authorize(Roles = "Administrador")]
public class DashboardController : ControllerBase
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly IPromotionRepository _promotionRepository;
    private readonly ILogger<DashboardController> _logger;

    public DashboardController(
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        IPromotionRepository promotionRepository,
        ILogger<DashboardController> logger)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _promotionRepository = promotionRepository;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene las estadísticas principales del dashboard
    /// </summary>
    [HttpGet("estadisticas")]
    [ProducesResponseType(typeof(OperationResponse<DashboardStatsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStats()
    {
        try
        {
            var allOrders = await _orderRepository.GetAllAsync();
            var allProducts = await _productRepository.GetAllAsync();
            var activePromotions = await _promotionRepository.GetActiveAsync();

            var today = DateTime.UtcNow.Date;
            var ordersToday = allOrders.Where(o => o.CreatedAt.Date == today).ToList();
            
            // Calculate total sales (only from delivered orders)
            var deliveredOrders = allOrders.Where(o => o.Status == OrderStatus.Entregado).ToList();
            decimal totalSales = deliveredOrders.Sum(o => o.Total);
            
            // Calculate products sold today
            int productsSoldToday = 0;
            foreach (var order in ordersToday)
            {
                productsSoldToday += order.Items.Sum(i => i.Quantity);
            }

            var response = new DashboardStatsResponse
            {
                TotalVentas = totalSales,
                PedidosHoy = ordersToday.Count,
                ProductosVendidos = allOrders.SelectMany(o => o.Items).Sum(i => i.Quantity),
                PromocionesActivas = activePromotions.Count(),
                VentasSemanales = await GetWeeklySalesData(),
                TopProductos = await GetTopProductsData()
            };

            return Ok(OperationResponse<DashboardStatsResponse>.SuccessResult(response));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener estadísticas del dashboard");
            return StatusCode(500, OperationResponse<DashboardStatsResponse>.ErrorResult("Error al obtener las estadísticas"));
        }
    }

    /// <summary>
    /// Obtiene las ventas de los últimos 7 días
    /// </summary>
    [HttpGet("ventas-semana")]
    [ProducesResponseType(typeof(OperationResponse<List<DailySalesResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetWeeklySales()
    {
        try
        {
            var sales = await GetWeeklySalesData();
            return Ok(OperationResponse<List<DailySalesResponse>>.SuccessResult(sales));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener ventas de la semana");
            return StatusCode(500, OperationResponse<List<DailySalesResponse>>.ErrorResult("Error al obtener las ventas"));
        }
    }

    /// <summary>
    /// Obtiene los productos más vendidos
    /// </summary>
    [HttpGet("top-productos")]
    [ProducesResponseType(typeof(OperationResponse<List<TopProductResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTopProducts()
    {
        try
        {
            var products = await GetTopProductsData();
            return Ok(OperationResponse<List<TopProductResponse>>.SuccessResult(products));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener productos más vendidos");
            return StatusCode(500, OperationResponse<List<TopProductResponse>>.ErrorResult("Error al obtener los productos"));
        }
    }

    private async Task<List<DailySalesResponse>> GetWeeklySalesData()
    {
        var orders = await _orderRepository.GetAllAsync();
        var today = DateTime.UtcNow.Date;
        var weekAgo = today.AddDays(-6);

        var dailySales = new List<DailySalesResponse>();
        
        for (int i = 0; i < 7; i++)
        {
            var date = weekAgo.AddDays(i);
            var dayOrders = orders.Where(o => o.CreatedAt.Date == date && o.Status == OrderStatus.Entregado).ToList();
            var total = dayOrders.Sum(o => o.Total);
            
            dailySales.Add(new DailySalesResponse
            {
                Dia = date.ToString("ddd", new System.Globalization.CultureInfo("es-ES")),
                Fecha = date,
                Monto = total
            });
        }

        return dailySales;
    }

    private async Task<List<TopProductResponse>> GetTopProductsData()
    {
        var orders = await _orderRepository.GetAllAsync();
        
        var productSales = orders
            .SelectMany(o => o.Items)
            .GroupBy(i => new { i.ProductId, i.ProductName })
            .Select(g => new TopProductResponse
            {
                ProductoId = g.Key.ProductId,
                Nombre = g.Key.ProductName ?? "Producto",
                Cantidad = g.Sum(i => i.Quantity)
            })
            .OrderByDescending(p => p.Cantidad)
            .Take(10)
            .ToList();

        return productSales;
    }
}

/// <summary>
/// Response de estadísticas del dashboard
/// </summary>
public class DashboardStatsResponse
{
    public decimal TotalVentas { get; set; }
    public int PedidosHoy { get; set; }
    public int ProductosVendidos { get; set; }
    public int PromocionesActivas { get; set; }
    public List<DailySalesResponse> VentasSemanales { get; set; } = new();
    public List<TopProductResponse> TopProductos { get; set; } = new();
}

/// <summary>
/// Response de ventas diarias
/// </summary>
public class DailySalesResponse
{
    public string Dia { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public decimal Monto { get; set; }
}

/// <summary>
/// Response de producto más vendido
/// </summary>
public class TopProductResponse
{
    public int ProductoId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int Cantidad { get; set; }
}
