// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.ExclusionsPerCustomers;

namespace RctDataFeed10.Api.Services.Foundations.ExclusionsPerCustomers;

public partial interface IExclusionsPerCustomerService
{
    ValueTask<ExclusionsPerCustomer> AddExclusionsPerCustomerAsync(ExclusionsPerCustomer ExclusionsPerCustomer);
    ValueTask<ExclusionsPerCustomer> RetrieveExclusionsPerCustomerByIdAsync(int id);
    ValueTask<IQueryable<ExclusionsPerCustomer>> RetrieveAllExclusionsPerCustomersAsync();
    ValueTask<ExclusionsPerCustomer> ModifyExclusionsPerCustomerAsync(ExclusionsPerCustomer ExclusionsPerCustomer);
    ValueTask<ExclusionsPerCustomer> RemoveExclusionsPerCustomerByIdAsync(int id);
}
