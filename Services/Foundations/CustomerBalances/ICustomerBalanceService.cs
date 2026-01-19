// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.CustomerBalances;

namespace RctDataFeed10.Api.Services.Foundations.CustomerBalances;

public partial interface ICustomerBalanceService
{
    ValueTask<CustomerBalance> AddCustomerBalanceAsync(CustomerBalance customerBalance);
    ValueTask<CustomerBalance> RetrieveCustomerBalanceByIdAsync(Guid id);
    ValueTask<IQueryable<CustomerBalance>> RetrieveAllCustomerBalancesAsync();
    ValueTask<CustomerBalance> ModifyCustomerBalanceAsync(CustomerBalance customerBalance);
    ValueTask<CustomerBalance> RemoveCustomerBalanceByIdAsync(Guid id);
}
