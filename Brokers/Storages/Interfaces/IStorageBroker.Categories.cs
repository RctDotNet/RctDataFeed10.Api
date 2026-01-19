// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.Categories;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial interface IStorageBroker
{
    ValueTask<Category> InsertCategoryAsync(Category category);
    ValueTask<IQueryable<Category>> SelectAllCategoriesAsync();
    ValueTask<Category?> SelectCategoryByIdAsync(Guid categoryId);
    ValueTask<Category> UpdateCategoryAsync(Category category);
    ValueTask<Category> DeleteCategoryAsync(Category category);
}
