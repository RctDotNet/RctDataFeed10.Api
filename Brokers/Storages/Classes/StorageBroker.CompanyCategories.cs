// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.CompanyCategories;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial class StorageBroker
{
    public DbSet<CompanyCategory> CompanyCategories { get; set; }

    public async ValueTask<CompanyCategory> InsertCompanyCategoryAsync(CompanyCategory companyCategory) =>
        await InsertAsync(companyCategory);

    public async ValueTask<IQueryable<CompanyCategory>> SelectAllCompanyCategoriesAsync() =>
        await SelectAllAsync<CompanyCategory>();

    public async ValueTask<CompanyCategory?> SelectCompanyCategoryByIdAsync(Guid id) =>
        await SelectAsync<CompanyCategory>(id);

    public async ValueTask<CompanyCategory> UpdateCompanyCategoryAsync(CompanyCategory companyCategory) =>
        await UpdateAsync(companyCategory);

    public async ValueTask<CompanyCategory> DeleteCompanyCategoryAsync(CompanyCategory companyCategory) =>
        await DeleteAsync(companyCategory);
}
