// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.CustomerBalances;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial interface IStorageBroker
{
    ValueTask<CustomerBalance> InsertCustomerBalanceAsync(CustomerBalance customerBalance);
    ValueTask<IQueryable<CustomerBalance>> SelectAllCustomerBalancesAsync();
    ValueTask<CustomerBalance?> SelectCustomerBalanceByIdAsync(Guid id);
    ValueTask<CustomerBalance> UpdateCustomerBalanceAsync(CustomerBalance customerBalance);
    ValueTask<CustomerBalance> DeleteCustomerBalanceAsync(CustomerBalance customerBalance);
}
