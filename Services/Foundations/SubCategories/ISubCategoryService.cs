// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.SubCategories;

namespace RctDataFeed10.Api.Services.Foundations.SubCategories;

public partial interface ISubCategoryService
{
    ValueTask<SubCategory> AddSubCategoryAsync(SubCategory subCategory);
    ValueTask<SubCategory> RetrieveSubCategoryByIdAsync(Guid id);
    ValueTask<IQueryable<SubCategory>> RetrieveAllSubCategoriesAsync();
    ValueTask<SubCategory> ModifySubCategoryAsync(SubCategory subCategory);
    ValueTask<SubCategory> RemoveSubCategoryByIdAsync(Guid id);
}
