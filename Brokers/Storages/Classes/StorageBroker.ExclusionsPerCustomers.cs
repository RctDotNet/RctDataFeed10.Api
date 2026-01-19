// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.ExclusionsPerCustomers;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial class StorageBroker
{
    public DbSet<ExclusionsPerCustomer> ExclusionsPerCustomers { get; set; }

    public async ValueTask<ExclusionsPerCustomer> InsertExclusionsPerCustomerAsync(ExclusionsPerCustomer ExclusionsPerCustomer) =>
        await InsertAsync(ExclusionsPerCustomer);

    public async ValueTask<IQueryable<ExclusionsPerCustomer>> SelectAllExclusionsPerCustomersAsync() =>
        await SelectAllAsync<ExclusionsPerCustomer>();

    public async ValueTask<ExclusionsPerCustomer> SelectExclusionsPerCustomerByIdAsync(int id) =>
        await SelectAsync<ExclusionsPerCustomer>(id);

    public async ValueTask<ExclusionsPerCustomer> UpdateExclusionsPerCustomerAsync(ExclusionsPerCustomer ExclusionsPerCustomer) =>
        await UpdateAsync(ExclusionsPerCustomer);

    public async ValueTask<ExclusionsPerCustomer> DeleteExclusionsPerCustomerAsync(ExclusionsPerCustomer ExclusionsPerCustomer) =>
        await DeleteAsync(ExclusionsPerCustomer);
}
