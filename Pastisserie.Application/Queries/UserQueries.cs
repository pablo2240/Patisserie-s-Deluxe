using MediatR;
using Pastisserie.Application.DTOs.Responses;

namespace Pastisserie.Application.Queries;

/// <summary>
/// Query para obtener un usuario por ID
/// </summary>
public class GetUserByIdQuery : IQuery<UserResponse?>
{
    public GetUserByIdQuery(int userId)
    {
        UserId = userId;
    }

    public int UserId { get; }
}

/// <summary>
/// Query para obtener un usuario por email
/// </summary>
public class GetUserByEmailQuery : IQuery<UserResponse?>
{
    public GetUserByEmailQuery(string email)
    {
        Email = email;
    }

    public string Email { get; }
}

/// <summary>
/// Query para obtener todos los usuarios
/// </summary>
public class GetAllUsersQuery : IQuery<List<UserResponse>>
{
    public GetAllUsersQuery()
    {
    }
}

/// <summary>
/// Query para obtener usuarios por rol
/// </summary>
public class GetUsersByRoleQuery : IQuery<List<UserResponse>>
{
    public GetUsersByRoleQuery(Domain.Enums.UserRole role)
    {
        Role = role;
    }

    public Domain.Enums.UserRole Role { get; }
}
