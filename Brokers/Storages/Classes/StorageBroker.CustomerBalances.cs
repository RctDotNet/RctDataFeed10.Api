// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.CustomerBalances;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial class StorageBroker
{
    public DbSet<CustomerBalance> CustomerBalances { get; set; }

    public async ValueTask<CustomerBalance> InsertCustomerBalanceAsync(CustomerBalance customerBalance) =>
        await InsertAsync(customerBalance);

    public async ValueTask<IQueryable<CustomerBalance>> SelectAllCustomerBalancesAsync() =>
        await SelectAllAsync<CustomerBalance>();

    public async ValueTask<CustomerBalance?> SelectCustomerBalanceByIdAsync(Guid id) =>
        await SelectAsync<CustomerBalance>(id);

    public async ValueTask<CustomerBalance> UpdateCustomerBalanceAsync(CustomerBalance customerBalance) =>
        await UpdateAsync(customerBalance);

    public async ValueTask<CustomerBalance> DeleteCustomerBalanceAsync(CustomerBalance customerBalance) =>
        await DeleteAsync(customerBalance);
}
