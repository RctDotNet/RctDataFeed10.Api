// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.Categories;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial class StorageBroker
{
    public DbSet<Category> Categories { get; set; }

    public async ValueTask<Category> InsertCategoryAsync(Category category) =>
        await InsertAsync(category);

    public async ValueTask<IQueryable<Category>> SelectAllCategoriesAsync() =>
        await SelectAllAsync<Category>();

    public async ValueTask<Category?> SelectCategoryByIdAsync(Guid id) =>
        await SelectAsync<Category>(id);

    public async ValueTask<Category> UpdateCategoryAsync(Category category) =>
        await UpdateAsync(category);

    public async ValueTask<Category> DeleteCategoryAsync(Category category) =>
        await DeleteAsync(category);
}
