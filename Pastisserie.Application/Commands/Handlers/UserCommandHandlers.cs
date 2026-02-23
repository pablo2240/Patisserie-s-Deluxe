using MediatR;
using Pastisserie.Application.DTOs.Responses;
using Pastisserie.Application.Interfaces;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Interfaces;

namespace Pastisserie.Application.Commands.Handlers;

/// <summary>
/// Handler para CreateUserCommand
/// </summary>
public class CreateUserHandler : IRequestHandler<CreateUserCommand, UserOperationResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordService _passwordService;

    public CreateUserHandler(IUserRepository userRepository, IPasswordService passwordService)
    {
        _userRepository = userRepository;
        _passwordService = passwordService;
    }

    public async Task<UserOperationResponse> Handle(CreateUserCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;

        // Verificar si el email ya existe
        if (await _userRepository.EmailExistsAsync(request.Email))
        {
            return new UserOperationResponse
            {
                Success = false,
                Message = "El correo electrónico ya está registrado"
            };
        }

        // Hashear la contraseña
        var passwordHash = _passwordService.HashPassword(request.Password);

        // Crear el usuario usando el factory method del dominio
        var user = User.Create(
            request.Email,
            passwordHash,
            request.FullName,
            request.PhoneNumber,
            request.Role
        );

        // Persistir el usuario
        var createdUser = await _userRepository.AddAsync(user);

        return new UserOperationResponse
        {
            Success = true,
            UserId = createdUser.Id,
            Message = "Usuario creado exitosamente",
            User = MapToResponse(createdUser)
        };
    }

    private static UserResponse MapToResponse(User user)
    {
        return new UserResponse
        {
            Id = user.Id,
            Email = user.Email,
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber,
            Role = user.Role,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };
    }
}

/// <summary>
/// Handler para UpdateUserCommand
/// </summary>
public class UpdateUserHandler : IRequestHandler<UpdateUserCommand, UserOperationResponse>
{
    private readonly IUserRepository _userRepository;

    public UpdateUserHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserOperationResponse> Handle(UpdateUserCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;

        var user = await _userRepository.GetByIdAsync(request.Id);
        if (user == null)
        {
            return new UserOperationResponse
            {
                Success = false,
                Message = "Usuario no encontrado"
            };
        }

        user.UpdateProfile(request.FullName, request.PhoneNumber);
        await _userRepository.UpdateAsync(user);

        return new UserOperationResponse
        {
            Success = true,
            Message = "Usuario actualizado exitosamente",
            User = MapToResponse(user)
        };
    }

    private static UserResponse MapToResponse(User user)
    {
        return new UserResponse
        {
            Id = user.Id,
            Email = user.Email,
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber,
            Role = user.Role,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };
    }
}

/// <summary>
/// Handler para LoginCommand
/// </summary>
public class LoginHandler : IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordService _passwordService;
    private readonly ITokenService _tokenService;

    public LoginHandler(IUserRepository userRepository, IPasswordService passwordService, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _passwordService = passwordService;
        _tokenService = tokenService;
    }

    public async Task<LoginResponse> Handle(LoginCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;

        var user = await _userRepository.GetByEmailAsync(request.Email);
        if (user == null)
        {
            return new LoginResponse
            {
                Success = false,
                Message = "Credenciales inválidas"
            };
        }

        if (!user.IsActive)
        {
            return new LoginResponse
            {
                Success = false,
                Message = "La cuenta está desactivada"
            };
        }

        if (!_passwordService.VerifyPassword(request.Password, user.PasswordHash))
        {
            return new LoginResponse
            {
                Success = false,
                Message = "Credenciales inválidas"
            };
        }

        var token = _tokenService.GenerateToken(user);

        return new LoginResponse
        {
            Success = true,
            Token = token,
            User = MapToResponse(user)
        };
    }

    private static UserResponse MapToResponse(User user)
    {
        return new UserResponse
        {
            Id = user.Id,
            Email = user.Email,
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber,
            Role = user.Role,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };
    }
}

/// <summary>
/// Handler para DeactivateUserCommand
/// </summary>
public class DeactivateUserHandler : IRequestHandler<DeactivateUserCommand, UserOperationResponse>
{
    private readonly IUserRepository _userRepository;

    public DeactivateUserHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserOperationResponse> Handle(DeactivateUserCommand command, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(command.UserId);
        if (user == null)
        {
            return new UserOperationResponse
            {
                Success = false,
                Message = "Usuario no encontrado"
            };
        }

        user.Deactivate();
        await _userRepository.UpdateAsync(user);

        return new UserOperationResponse
        {
            Success = true,
            Message = "Usuario desactivado exitosamente"
        };
    }
}

/// <summary>
/// Handler para ActivateUserCommand
/// </summary>
public class ActivateUserHandler : IRequestHandler<ActivateUserCommand, UserOperationResponse>
{
    private readonly IUserRepository _userRepository;

    public ActivateUserHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserOperationResponse> Handle(ActivateUserCommand command, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(command.UserId);
        if (user == null)
        {
            return new UserOperationResponse
            {
                Success = false,
                Message = "Usuario no encontrado"
            };
        }

        user.Activate();
        await _userRepository.UpdateAsync(user);

        return new UserOperationResponse
        {
            Success = true,
            Message = "Usuario activado exitosamente"
        };
    }
}

/// <summary>
/// Handler para DeleteUserCommand
/// </summary>
public class DeleteUserHandler : IRequestHandler<DeleteUserCommand, UserOperationResponse>
{
    private readonly IUserRepository _userRepository;

    public DeleteUserHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserOperationResponse> Handle(DeleteUserCommand command, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(command.UserId);
        if (user == null)
        {
            return new UserOperationResponse
            {
                Success = false,
                Message = "Usuario no encontrado"
            };
        }

        await _userRepository.DeleteAsync(command.UserId);

        return new UserOperationResponse
        {
            Success = true,
            Message = "Usuario eliminado exitosamente"
        };
    }
}
