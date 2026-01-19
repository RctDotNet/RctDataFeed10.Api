// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.Customers;

namespace RctDataFeed10.Api.Services.Foundations.Customers;

public partial interface ICustomerService
{
    ValueTask<Customer> AddCustomerAsync(Customer customer);
    ValueTask<Customer> RetrieveCustomerByIdAsync(Guid id);
    ValueTask<IQueryable<Customer>> RetrieveAllCustomersAsync();
    ValueTask<Customer> ModifyCustomerAsync(Customer customer);
    ValueTask<Customer> RemoveCustomerByIdAsync(Guid id);
    ValueTask<List<Customer>> RetrieveCustomersByNameAsync(string name);
}
