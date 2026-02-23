using MediatR;
using Pastisserie.Application.DTOs.Requests;
using Pastisserie.Application.DTOs.Responses;

namespace Pastisserie.Application.Commands;

/// <summary>
/// Comando para crear una nueva categoría
/// </summary>
public class CreateCategoryCommand : ICommand<CategoryOperationResponse>
{
    public CreateCategoryCommand(CreateCategoryRequest request)
    {
        Request = request;
    }

    public CreateCategoryRequest Request { get; }
}

/// <summary>
/// Comando para actualizar una categoría existente
/// </summary>
public class UpdateCategoryCommand : ICommand<CategoryOperationResponse>
{
    public UpdateCategoryCommand(UpdateCategoryRequest request)
    {
        Request = request;
    }

    public UpdateCategoryRequest Request { get; }
}

/// <summary>
/// Comando para desactivar una categoría
/// </summary>
public class DeactivateCategoryCommand : ICommand<CategoryOperationResponse>
{
    public DeactivateCategoryCommand(int categoryId)
    {
        CategoryId = categoryId;
    }

    public int CategoryId { get; }
}

/// <summary>
/// Comando para activar una categoría
/// </summary>
public class ActivateCategoryCommand : ICommand<CategoryOperationResponse>
{
    public ActivateCategoryCommand(int categoryId)
    {
        CategoryId = categoryId;
    }

    public int CategoryId { get; }
}

/// <summary>
/// Comando para eliminar una categoría
/// </summary>
public class DeleteCategoryCommand : ICommand<CategoryOperationResponse>
{
    public DeleteCategoryCommand(int categoryId)
    {
        CategoryId = categoryId;
    }

    public int CategoryId { get; }
}
