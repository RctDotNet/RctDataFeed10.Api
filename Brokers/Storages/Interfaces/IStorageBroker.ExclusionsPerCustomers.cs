// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.ExclusionsPerCustomers;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial interface IStorageBroker
{
    ValueTask<ExclusionsPerCustomer> InsertExclusionsPerCustomerAsync(ExclusionsPerCustomer ExclusionsPerCustomer);
    ValueTask<IQueryable<ExclusionsPerCustomer>> SelectAllExclusionsPerCustomersAsync();
    ValueTask<ExclusionsPerCustomer> SelectExclusionsPerCustomerByIdAsync(int id);
    ValueTask<ExclusionsPerCustomer> UpdateExclusionsPerCustomerAsync(ExclusionsPerCustomer ExclusionsPerCustomer);
    ValueTask<ExclusionsPerCustomer> DeleteExclusionsPerCustomerAsync(ExclusionsPerCustomer ExclusionsPerCustomer);
}
