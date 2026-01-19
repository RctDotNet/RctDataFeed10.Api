// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.SubCategories;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial class StorageBroker
{
    public DbSet<SubCategory> SubCategories { get; set; }

    public async ValueTask<SubCategory> InsertSubCategoryAsync(SubCategory subCategory) =>
        await InsertAsync(subCategory);

    public async ValueTask<IQueryable<SubCategory>> SelectAllSubCategoriesAsync() =>
        await SelectAllAsync<SubCategory>();

    public async ValueTask<SubCategory?> SelectSubCategoryByIdAsync(Guid id) =>
        await SelectAsync<SubCategory>(id);

    public async ValueTask<SubCategory> UpdateSubCategoryAsync(SubCategory subCategory) =>
        await UpdateAsync(subCategory);

    public async ValueTask<SubCategory> DeleteSubCategoryAsync(SubCategory subCategory) =>
        await DeleteAsync(subCategory);
}
