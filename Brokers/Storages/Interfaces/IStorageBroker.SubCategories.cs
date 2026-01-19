// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.SubCategories;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial interface IStorageBroker
{
    ValueTask<SubCategory> InsertSubCategoryAsync(SubCategory subCategory);
    ValueTask<IQueryable<SubCategory>> SelectAllSubCategoriesAsync();
    ValueTask<SubCategory?> SelectSubCategoryByIdAsync(Guid id);
    ValueTask<SubCategory> UpdateSubCategoryAsync(SubCategory subCategory);
    ValueTask<SubCategory> DeleteSubCategoryAsync(SubCategory subCategory);
}
