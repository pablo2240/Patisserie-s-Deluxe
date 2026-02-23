using MediatR;
using Pastisserie.Application.DTOs.Responses;
using Pastisserie.Domain.Entities;
using Pastisserie.Domain.Interfaces;

namespace Pastisserie.Application.Queries.Handlers;

/// <summary>
/// Handler para GetCategoryByIdQuery
/// </summary>
public class GetCategoryByIdHandler : IRequestHandler<GetCategoryByIdQuery, CategoryResponse?>
{
    private readonly ICategoryRepository _categoryRepository;

    public GetCategoryByIdHandler(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<CategoryResponse?> Handle(GetCategoryByIdQuery query, CancellationToken cancellationToken)
    {
        var category = await _categoryRepository.GetByIdAsync(query.CategoryId);
        return category == null ? null : MapToResponse(category);
    }

    private static CategoryResponse MapToResponse(Category category) => new()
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

/// <summary>
/// Handler para GetAllCategoriesQuery
/// </summary>
public class GetAllCategoriesHandler : IRequestHandler<GetAllCategoriesQuery, CategoryListResponse>
{
    private readonly ICategoryRepository _categoryRepository;

    public GetAllCategoriesHandler(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<CategoryListResponse> Handle(GetAllCategoriesQuery query, CancellationToken cancellationToken)
    {
        var categories = await _categoryRepository.GetAllAsync();
        return new CategoryListResponse
        {
            Categories = categories.Select(MapToResponse).ToList(),
            TotalCount = categories.Count()
        };
    }

    private static CategoryResponse MapToResponse(Category category) => new()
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

/// <summary>
/// Handler para GetActiveCategoriesQuery
/// </summary>
public class GetActiveCategoriesHandler : IRequestHandler<GetActiveCategoriesQuery, CategoryListResponse>
{
    private readonly ICategoryRepository _categoryRepository;

    public GetActiveCategoriesHandler(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<CategoryListResponse> Handle(GetActiveCategoriesQuery query, CancellationToken cancellationToken)
    {
        var categories = await _categoryRepository.GetActiveAsync();
        return new CategoryListResponse
        {
            Categories = categories.Select(MapToResponse).ToList(),
            TotalCount = categories.Count()
        };
    }

    private static CategoryResponse MapToResponse(Category category) => new()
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
