using MediatR;
using Pastisserie.Application.DTOs.Responses;

namespace Pastisserie.Application.Queries;

/// <summary>
/// Query para obtener una categoría por ID
/// </summary>
public class GetCategoryByIdQuery : IQuery<CategoryResponse?>
{
    public GetCategoryByIdQuery(int categoryId)
    {
        CategoryId = categoryId;
    }

    public int CategoryId { get; }
}

/// <summary>
/// Query para obtener todas las categorías
/// </summary>
public class GetAllCategoriesQuery : IQuery<CategoryListResponse>
{
    public GetAllCategoriesQuery()
    {
    }
}

/// <summary>
/// Query para obtener categorías activas
/// </summary>
public class GetActiveCategoriesQuery : IQuery<CategoryListResponse>
{
    public GetActiveCategoriesQuery()
    {
    }
}
