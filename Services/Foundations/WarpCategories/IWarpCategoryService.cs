// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.WarpCategories;

namespace RctDataFeed10.Api.Services.Foundations.WarpCategories;

public partial interface IWarpCategoryService
{
    ValueTask<WarpCategory> AddWarpCategoryAsync(WarpCategory warpCategory);
    ValueTask<WarpCategory> RetrieveWarpCategoryByIdAsync(Guid id);
    ValueTask<IQueryable<WarpCategory>> RetrieveAllWarpCategoriesAsync();
    ValueTask<WarpCategory> ModifyWarpCategoryAsync(WarpCategory warpCategory);
    ValueTask<WarpCategory> RemoveWarpCategoryByIdAsync(Guid id);
}
