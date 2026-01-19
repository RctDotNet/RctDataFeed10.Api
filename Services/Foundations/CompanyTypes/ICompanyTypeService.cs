// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.CompanyTypes;

namespace RctDataFeed10.Api.Services.Foundations.CompanyTypes;

public partial interface ICompanyTypeService
{
    ValueTask<CompanyType> AddCompanyTypeAsync(CompanyType companyType);
    ValueTask<CompanyType> RetrieveCompanyTypeByIdAsync(Guid id);
    ValueTask<IQueryable<CompanyType>> RetrieveAllCompanyTypesAsync();
    ValueTask<CompanyType> ModifyCompanyTypeAsync(CompanyType companyType);
    ValueTask<CompanyType> RemoveCompanyTypeByIdAsync(Guid id);
}
