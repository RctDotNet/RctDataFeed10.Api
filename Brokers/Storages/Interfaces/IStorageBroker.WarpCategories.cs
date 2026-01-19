// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.WarpCategories;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial interface IStorageBroker
{
    ValueTask<WarpCategory> InsertWarpCategoryAsync(WarpCategory warpCategory);
    ValueTask<IQueryable<WarpCategory>> SelectAllWarpCategoriesAsync();
    ValueTask<WarpCategory?> SelectWarpCategoryByIdAsync(Guid id);
    ValueTask<WarpCategory> UpdateWarpCategoryAsync(WarpCategory warpCategory);
    ValueTask<WarpCategory> DeleteWarpCategoryAsync(WarpCategory warpCategory);
}
