// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.Categories;

namespace RctDataFeed10.Api.Services.Foundations.Categories;

public partial interface ICategoryService
{
    ValueTask<Category> AddCategoryAsync(Category category);
    ValueTask<Category> RetrieveCategoryByIdAsync(Guid id);
    ValueTask<IQueryable<Category>> RetrieveAllCategoriesAsync();
    ValueTask<Category> ModifyCategoryAsync(Category category);
    ValueTask<Category> RemoveCategoryByIdAsync(Guid id);
}
