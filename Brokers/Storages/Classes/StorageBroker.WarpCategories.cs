// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.WarpCategories;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial class StorageBroker
{
    public DbSet<WarpCategory> WarpCategories { get; set; }

    public async ValueTask<WarpCategory> InsertWarpCategoryAsync(WarpCategory warpCategory) =>
        await InsertAsync(warpCategory);

    public async ValueTask<IQueryable<WarpCategory>> SelectAllWarpCategoriesAsync() =>
        await SelectAllAsync<WarpCategory>();

    public async ValueTask<WarpCategory?> SelectWarpCategoryByIdAsync(Guid id) =>
        await SelectAsync<WarpCategory>(id);

    public async ValueTask<WarpCategory> UpdateWarpCategoryAsync(WarpCategory warpCategory) =>
        await UpdateAsync(warpCategory);

    public async ValueTask<WarpCategory> DeleteWarpCategoryAsync(WarpCategory warpCategory) =>
        await DeleteAsync(warpCategory);
}
