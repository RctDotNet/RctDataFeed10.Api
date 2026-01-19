// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.WarpSubCategories;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial interface IStorageBroker
{
    ValueTask<WarpSubCategory> InsertWarpSubCategoryAsync(WarpSubCategory warpSubCategory);
    ValueTask<IQueryable<WarpSubCategory>> SelectAllWarpSubCategoriesAsync();
    ValueTask<WarpSubCategory?> SelectWarpSubCategoryByIdAsync(Guid id);
    ValueTask<WarpSubCategory> UpdateWarpSubCategoryAsync(WarpSubCategory warpSubCategory);
    ValueTask<WarpSubCategory> DeleteWarpSubCategoryAsync(WarpSubCategory warpSubCategory);
}
