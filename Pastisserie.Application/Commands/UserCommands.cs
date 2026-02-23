using MediatR;
using Pastisserie.Application.DTOs.Requests;
using Pastisserie.Application.DTOs.Responses;

namespace Pastisserie.Application.Commands;

/// <summary>
/// Comando para crear un nuevo usuario
/// </summary>
public class CreateUserCommand : ICommand<UserOperationResponse>
{
    public CreateUserCommand(CreateUserRequest request)
    {
        Request = request;
    }

    public CreateUserRequest Request { get; }
}

/// <summary>
/// Comando para actualizar un usuario existente
/// </summary>
public class UpdateUserCommand : ICommand<UserOperationResponse>
{
    public UpdateUserCommand(UpdateUserRequest request)
    {
        Request = request;
    }

    public UpdateUserRequest Request { get; }
}

/// <summary>
/// Comando para actualizar la contraseña de un usuario
/// </summary>
public class UpdateUserPasswordCommand : ICommand<UserOperationResponse>
{
    public UpdateUserPasswordCommand(UpdateUserPasswordRequest request)
    {
        Request = request;
    }

    public UpdateUserPasswordRequest Request { get; }
}

/// <summary>
/// Comando para autenticar un usuario
/// </summary>
public class LoginCommand : ICommand<LoginResponse>
{
    public LoginCommand(LoginRequest request)
    {
        Request = request;
    }

    public LoginRequest Request { get; }
}

/// <summary>
/// Comando para desactivar un usuario
/// </summary>
public class DeactivateUserCommand : ICommand<UserOperationResponse>
{
    public DeactivateUserCommand(int userId)
    {
        UserId = userId;
    }

    public int UserId { get; }
}

/// <summary>
/// Comando para activar un usuario
/// </summary>
public class ActivateUserCommand : ICommand<UserOperationResponse>
{
    public ActivateUserCommand(int userId)
    {
        UserId = userId;
    }

    public int UserId { get; }
}

/// <summary>
/// Comando para eliminar un usuario
/// </summary>
public class DeleteUserCommand : ICommand<UserOperationResponse>
{
    public DeleteUserCommand(int userId)
    {
        UserId = userId;
    }

    public int UserId { get; }
}
