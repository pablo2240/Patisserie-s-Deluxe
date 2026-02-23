using MediatR;
using Pastisserie.Application.DTOs.Responses;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Interfaces;

namespace Pastisserie.Application.Commands.Handlers;

/// <summary>
/// Handler para CreateCategoryCommand
/// </summary>
public class CreateCategoryHandler : IRequestHandler<CreateCategoryCommand, CategoryOperationResponse>
{
    private readonly ICategoryRepository _categoryRepository;

    public CreateCategoryHandler(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<CategoryOperationResponse> Handle(CreateCategoryCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;

        var category = Category.Create(
            request.Name,
            request.Description,
            request.ImageUrl,
            request.DisplayOrder
        );

        var createdCategory = await _categoryRepository.AddAsync(category);

        return new CategoryOperationResponse
        {
            Success = true,
            CategoryId = createdCategory.Id,
            Message = "Categoría creada exitosamente",
            Category = MapToResponse(createdCategory)
        };
    }

    private static CategoryResponse MapToResponse(Category category)
    {
        return new CategoryResponse
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            ImageUrl = category.ImageUrl,
            DisplayOrder = category.DisplayOrder,
            IsActive = category.IsActive,
            ProductCount = 0,
            CreatedAt = category.CreatedAt,
            UpdatedAt = category.UpdatedAt
        };
    }
}

/// <summary>
/// Handler para UpdateCategoryCommand
/// </summary>
public class UpdateCategoryHandler : IRequestHandler<UpdateCategoryCommand, CategoryOperationResponse>
{
    private readonly ICategoryRepository _categoryRepository;

    public UpdateCategoryHandler(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<CategoryOperationResponse> Handle(UpdateCategoryCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;

        var category = await _categoryRepository.GetByIdAsync(request.Id);
        if (category == null)
        {
            return new CategoryOperationResponse
            {
                Success = false,
                Message = "Categoría no encontrada"
            };
        }

        category.Update(request.Name, request.Description, request.ImageUrl, request.DisplayOrder);
        await _categoryRepository.UpdateAsync(category);

        return new CategoryOperationResponse
        {
            Success = true,
            Message = "Categoría actualizada exitosamente",
            Category = MapToResponse(category)
        };
    }

    private static CategoryResponse MapToResponse(Category category)
    {
        return new CategoryResponse
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            ImageUrl = category.ImageUrl,
            DisplayOrder = category.DisplayOrder,
            IsActive = category.IsActive,
            ProductCount = category.ProductCount,
            CreatedAt = category.CreatedAt,
            UpdatedAt = category.UpdatedAt
        };
    }
}

/// <summary>
/// Handler para DeactivateCategoryCommand
/// </summary>
public class DeactivateCategoryHandler : IRequestHandler<DeactivateCategoryCommand, CategoryOperationResponse>
{
    private readonly ICategoryRepository _categoryRepository;

    public DeactivateCategoryHandler(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<CategoryOperationResponse> Handle(DeactivateCategoryCommand command, CancellationToken cancellationToken)
    {
        var category = await _categoryRepository.GetByIdAsync(command.CategoryId);
        if (category == null)
        {
            return new CategoryOperationResponse
            {
                Success = false,
                Message = "Categoría no encontrada"
            };
        }

        category.Deactivate();
        await _categoryRepository.UpdateAsync(category);

        return new CategoryOperationResponse
        {
            Success = true,
            Message = "Categoría desactivada exitosamente"
        };
    }
}

/// <summary>
/// Handler para ActivateCategoryCommand
/// </summary>
public class ActivateCategoryHandler : IRequestHandler<ActivateCategoryCommand, CategoryOperationResponse>
{
    private readonly ICategoryRepository _categoryRepository;

    public ActivateCategoryHandler(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<CategoryOperationResponse> Handle(ActivateCategoryCommand command, CancellationToken cancellationToken)
    {
        var category = await _categoryRepository.GetByIdAsync(command.CategoryId);
        if (category == null)
        {
            return new CategoryOperationResponse
            {
                Success = false,
                Message = "Categoría no encontrada"
            };
        }

        category.Activate();
        await _categoryRepository.UpdateAsync(category);

        return new CategoryOperationResponse
        {
            Success = true,
            Message = "Categoría activada exitosamente"
        };
    }
}

/// <summary>
/// Handler para DeleteCategoryCommand
/// </summary>
public class DeleteCategoryHandler : IRequestHandler<DeleteCategoryCommand, CategoryOperationResponse>
{
    private readonly ICategoryRepository _categoryRepository;

    public DeleteCategoryHandler(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<CategoryOperationResponse> Handle(DeleteCategoryCommand command, CancellationToken cancellationToken)
    {
        var category = await _categoryRepository.GetByIdAsync(command.CategoryId);
        if (category == null)
        {
            return new CategoryOperationResponse
            {
                Success = false,
                Message = "Categoría no encontrada"
            };
        }

        if (category.HasProducts())
        {
            return new CategoryOperationResponse
            {
                Success = false,
                Message = "No se puede eliminar una categoría con productos asociados"
            };
        }

        await _categoryRepository.DeleteAsync(command.CategoryId);

        return new CategoryOperationResponse
        {
            Success = true,
            Message = "Categoría eliminada exitosamente"
        };
    }
}
