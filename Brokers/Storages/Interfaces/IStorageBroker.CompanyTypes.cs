// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.CompanyTypes;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial interface IStorageBroker
{
    ValueTask<CompanyType> InsertCompanyTypeAsync(CompanyType companyType);
    ValueTask<IQueryable<CompanyType>> SelectAllCompanyTypesAsync();
    ValueTask<CompanyType?> SelectCompanyTypeByIdAsync(Guid id);
    ValueTask<CompanyType> UpdateCompanyTypeAsync(CompanyType companyType);
    ValueTask<CompanyType> DeleteCompanyTypeAsync(CompanyType companyType);
}
