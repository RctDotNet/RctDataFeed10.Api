// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.CompanyCategories;

namespace RctDataFeed10.Api.Services.Foundations.CompanyCategories;

public partial interface ICompanyCategoryService
{
    ValueTask<CompanyCategory> AddCompanyCategoryAsync(CompanyCategory companyCategory);
    ValueTask<CompanyCategory> RetrieveCompanyCategoryByIdAsync(Guid id);
    ValueTask<IQueryable<CompanyCategory>> RetrieveAllCompanyCategoriesAsync();
    ValueTask<CompanyCategory> ModifyCompanyCategoryAsync(CompanyCategory companyCategory);
    ValueTask<CompanyCategory> RemoveCompanyCategoryByIdAsync(Guid id);
}
