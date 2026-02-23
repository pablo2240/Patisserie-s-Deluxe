using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pastisserie.Application.DTOs.Responses;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Interfaces;

namespace Pastisserie.API.Controllers;

/// <summary>
/// Controlador para la gestión de usuarios
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<UsersController> _logger;

    public UsersController(
        IUserRepository userRepository,
        ILogger<UsersController> logger)
    {
        _userRepository = userRepository;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene el perfil del usuario actual
    /// </summary>
    [HttpGet("perfil")]
    [ProducesResponseType(typeof(OperationResponse<UserProfileResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OperationResponse<UserProfileResponse>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProfile()
    {
        try
        {
            var userId = GetUserId();
            var user = await _userRepository.GetByIdAsync(userId);
            
            if (user == null)
            {
                return NotFound(OperationResponse<UserProfileResponse>.ErrorResult("Usuario no encontrado"));
            }

            return Ok(OperationResponse<UserProfileResponse>.SuccessResult(MapToUserProfileResponse(user)));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener perfil");
            return StatusCode(500, OperationResponse<UserProfileResponse>.ErrorResult("Error al obtener el perfil"));
        }
    }

    /// <summary>
    /// Actualiza el perfil del usuario actual
    /// </summary>
    [HttpPut("perfil")]
    [ProducesResponseType(typeof(OperationResponse<UserProfileResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OperationResponse<UserProfileResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(OperationResponse<UserProfileResponse>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
    {
        try
        {
            var userId = GetUserId();
            var user = await _userRepository.GetByIdAsync(userId);
            
            if (user == null)
            {
                return NotFound(OperationResponse<UserProfileResponse>.ErrorResult("Usuario no encontrado"));
            }

            if (string.IsNullOrWhiteSpace(request.NombreCompleto))
            {
                return BadRequest(OperationResponse<UserProfileResponse>.ErrorResult("El nombre completo es requerido"));
            }

            user.UpdateProfile(request.NombreCompleto, request.Telefono ?? string.Empty);
            await _userRepository.UpdateAsync(user);

            _logger.LogInformation("Perfil de usuario {UserId} actualizado", userId);

            return Ok(OperationResponse<UserProfileResponse>.SuccessResult(
                MapToUserProfileResponse(user), 
                "Perfil actualizado exitosamente"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar perfil");
            return StatusCode(500, OperationResponse<UserProfileResponse>.ErrorResult("Error al actualizar el perfil"));
        }
    }

    /// <summary>
    /// Obtiene las direcciones del usuario actual
    /// </summary>
    [HttpGet("direcciones")]
    [ProducesResponseType(typeof(OperationResponse<List<AddressResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAddresses()
    {
        try
        {
            var userId = GetUserId();
            var user = await _userRepository.GetByIdAsync(userId);
            
            if (user == null)
            {
                return NotFound(OperationResponse<List<AddressResponse>>.ErrorResult("Usuario no encontrado"));
            }

            var addresses = new List<AddressResponse>();
            if (user.Address != null)
            {
                addresses.Add(MapToAddressResponse(user.Address));
            }

            return Ok(OperationResponse<List<AddressResponse>>.SuccessResult(addresses));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener direcciones");
            return StatusCode(500, OperationResponse<List<AddressResponse>>.ErrorResult("Error al obtener las direcciones"));
        }
    }

    /// <summary>
    /// Agrega una nueva dirección
    /// </summary>
    [HttpPost("direcciones")]
    [ProducesResponseType(typeof(OperationResponse<AddressResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(OperationResponse<AddressResponse>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddAddress([FromBody] CreateAddressRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Direccion))
            {
                return BadRequest(OperationResponse<AddressResponse>.ErrorResult("La dirección es requerida"));
            }

            var userId = GetUserId();
            var user = await _userRepository.GetByIdAsync(userId);
            
            if (user == null)
            {
                return NotFound(OperationResponse<AddressResponse>.ErrorResult("Usuario no encontrado"));
            }

            // Create new address
            var address = Address.Create(
                userId: userId,
                addressLine: request.Direccion,
                barrioId: request.BarrioId > 0 ? request.BarrioId : 1, // Default barrio
                latitude: request.Latitud,
                longitude: request.Longitud
            );

            user.AssignAddress(address);
            await _userRepository.UpdateAsync(user);

            _logger.LogInformation("Dirección agregada para usuario {UserId}", userId);

            return CreatedAtAction(nameof(GetAddresses), 
                OperationResponse<AddressResponse>.SuccessResult(
                    MapToAddressResponse(address), 
                    "Dirección agregada exitosamente"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al agregar dirección");
            return StatusCode(500, OperationResponse<AddressResponse>.ErrorResult("Error al agregar la dirección"));
        }
    }

    /// <summary>
    /// Actualiza una dirección
    /// </summary>
    [HttpPut("direcciones/{id}")]
    [ProducesResponseType(typeof(OperationResponse<AddressResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OperationResponse<AddressResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(OperationResponse<AddressResponse>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAddress(int id, [FromBody] UpdateAddressRequest request)
    {
        try
        {
            var userId = GetUserId();
            var user = await _userRepository.GetByIdAsync(userId);
            
            if (user == null || user.Address == null || user.Address.Id != id)
            {
                return NotFound(OperationResponse<AddressResponse>.ErrorResult("Dirección no encontrada"));
            }

            if (string.IsNullOrWhiteSpace(request.Direccion))
            {
                return BadRequest(OperationResponse<AddressResponse>.ErrorResult("La dirección es requerida"));
            }

            user.Address.Update(
                addressLine: request.Direccion,
                barrioId: request.BarrioId > 0 ? request.BarrioId : user.Address.BarrioId,
                latitude: request.Latitud > 0 ? request.Latitud : user.Address.Latitude,
                longitude: request.Longitud > 0 ? request.Longitud : user.Address.Longitude
            );

            await _userRepository.UpdateAsync(user);

            _logger.LogInformation("Dirección {AddressId} actualizada", id);

            return Ok(OperationResponse<AddressResponse>.SuccessResult(
                MapToAddressResponse(user.Address), 
                "Dirección actualizada exitosamente"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar dirección {AddressId}", id);
            return StatusCode(500, OperationResponse<AddressResponse>.ErrorResult("Error al actualizar la dirección"));
        }
    }

    /// <summary>
    /// Elimina una dirección
    /// </summary>
    [HttpDelete("direcciones/{id}")]
    [ProducesResponseType(typeof(OperationResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OperationResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAddress(int id)
    {
        try
        {
            var userId = GetUserId();
            var user = await _userRepository.GetByIdAsync(userId);
            
            if (user == null || user.Address == null || user.Address.Id != id)
            {
                return NotFound(OperationResponse<string>.ErrorResult("Dirección no encontrada"));
            }

            user.Address.Deactivate();
            await _userRepository.UpdateAsync(user);

            _logger.LogInformation("Dirección {AddressId} eliminada", id);

            return Ok(OperationResponse<string>.SuccessResult("Dirección eliminada exitosamente"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar dirección {AddressId}", id);
            return StatusCode(500, OperationResponse<string>.ErrorResult("Error al eliminar la dirección"));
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

    private UserProfileResponse MapToUserProfileResponse(User user)
    {
        return new UserProfileResponse
        {
            Id = user.Id,
            Email = user.Email,
            NombreCompleto = user.FullName,
            Telefono = user.PhoneNumber,
            Rol = user.Role.ToString(),
            EstaActivo = user.IsActive,
            FechaRegistro = user.CreatedAt
        };
    }

    private AddressResponse MapToAddressResponse(Address address)
    {
        return new AddressResponse
        {
            Id = address.Id,
            UsuarioId = address.UserId,
            Direccion = address.AddressLine,
            BarrioId = address.BarrioId,
            Latitud = address.Latitude,
            Longitud = address.Longitude,
            EstaActiva = address.IsActive,
            FechaCreacion = address.CreatedAt
        };
    }
}

/// <summary>
/// Request para actualizar perfil
/// </summary>
public class UpdateProfileRequest
{
    public string NombreCompleto { get; set; } = string.Empty;
    public string? Telefono { get; set; }
}

/// <summary>
/// Request para crear dirección
/// </summary>
public class CreateAddressRequest
{
    public string Direccion { get; set; } = string.Empty;
    public int BarrioId { get; set; }
    public double Latitud { get; set; }
    public double Longitud { get; set; }
}

/// <summary>
/// Request para actualizar dirección
/// </summary>
public class UpdateAddressRequest
{
    public string Direccion { get; set; } = string.Empty;
    public int BarrioId { get; set; }
    public double Latitud { get; set; }
    public double Longitud { get; set; }
}

/// <summary>
/// Response de perfil de usuario
/// </summary>
public class UserProfileResponse
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string Rol { get; set; } = string.Empty;
    public bool EstaActivo { get; set; }
    public DateTime FechaRegistro { get; set; }
}

/// <summary>
/// Response de dirección
/// </summary>
public class AddressResponse
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public string Direccion { get; set; } = string.Empty;
    public int BarrioId { get; set; }
    public double Latitud { get; set; }
    public double Longitud { get; set; }
    public bool EstaActiva { get; set; }
    public DateTime FechaCreacion { get; set; }
}
