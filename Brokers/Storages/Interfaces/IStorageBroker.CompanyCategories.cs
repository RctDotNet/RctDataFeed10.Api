// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.CompanyCategories;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial interface IStorageBroker
{
    ValueTask<CompanyCategory> InsertCompanyCategoryAsync(CompanyCategory companyCategory);
    ValueTask<IQueryable<CompanyCategory>> SelectAllCompanyCategoriesAsync();
    ValueTask<CompanyCategory?> SelectCompanyCategoryByIdAsync(Guid id);
    ValueTask<CompanyCategory> UpdateCompanyCategoryAsync(CompanyCategory companyCategory);
    ValueTask<CompanyCategory> DeleteCompanyCategoryAsync(CompanyCategory companyCategory);
}
