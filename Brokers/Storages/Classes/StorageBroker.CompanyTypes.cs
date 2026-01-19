// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.CompanyTypes;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial class StorageBroker
{
    public DbSet<CompanyType> CompanyTypes { get; set; }

    public async ValueTask<CompanyType> InsertCompanyTypeAsync(CompanyType companyType) =>
        await InsertAsync(companyType);

    public async ValueTask<IQueryable<CompanyType>> SelectAllCompanyTypesAsync() =>
        await SelectAllAsync<CompanyType>();

    public async ValueTask<CompanyType?> SelectCompanyTypeByIdAsync(Guid id) =>
        await SelectAsync<CompanyType>(id);

    public async ValueTask<CompanyType> UpdateCompanyTypeAsync(CompanyType companyType) =>
        await UpdateAsync(companyType);

    public async ValueTask<CompanyType> DeleteCompanyTypeAsync(CompanyType companyType) =>
        await DeleteAsync(companyType);
}
