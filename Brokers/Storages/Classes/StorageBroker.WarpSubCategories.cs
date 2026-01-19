// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.WarpSubCategories;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial class StorageBroker
{
    public DbSet<WarpSubCategory> WarpSubCategories { get; set; }

    public async ValueTask<WarpSubCategory> InsertWarpSubCategoryAsync(WarpSubCategory warpSubCategory) =>
        await InsertAsync(warpSubCategory);

    public async ValueTask<IQueryable<WarpSubCategory>> SelectAllWarpSubCategoriesAsync() =>
        await SelectAllAsync<WarpSubCategory>();

    public async ValueTask<WarpSubCategory?> SelectWarpSubCategoryByIdAsync(Guid id) =>
        await SelectAsync<WarpSubCategory>(id);

    public async ValueTask<WarpSubCategory> UpdateWarpSubCategoryAsync(WarpSubCategory warpSubCategory) =>
        await UpdateAsync(warpSubCategory);

    public async ValueTask<WarpSubCategory> DeleteWarpSubCategoryAsync(WarpSubCategory warpSubCategory) =>
        await DeleteAsync(warpSubCategory);
}
