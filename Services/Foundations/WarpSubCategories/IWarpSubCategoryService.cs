// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.WarpSubCategories;

namespace RctDataFeed10.Api.Services.Foundations.WarpSubCategories;

public partial interface IWarpSubCategoryService
{
    ValueTask<WarpSubCategory> AddWarpSubCategoryAsync(WarpSubCategory warpSubCategory);
    ValueTask<WarpSubCategory> RetrieveWarpSubCategoryByIdAsync(Guid id);
    ValueTask<IQueryable<WarpSubCategory>> RetrieveAllWarpSubCategoriesAsync();
    ValueTask<WarpSubCategory> ModifyWarpSubCategoryAsync(WarpSubCategory warpSubCategory);
    ValueTask<WarpSubCategory> RemoveWarpSubCategoryByIdAsync(Guid id);
}
