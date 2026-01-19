// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.Customers;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial interface IStorageBroker
{
    ValueTask<Customer> InsertCustomerAsync(Customer customer);
    ValueTask<IQueryable<Customer>> SelectAllCustomersAsync();
    ValueTask<Customer?> SelectCustomerByIdAsync(Guid id);
    ValueTask<Customer> UpdateCustomerAsync(Customer customer);
    ValueTask<Customer> DeleteCustomerAsync(Customer customer);
    ValueTask<List<Customer>> SelectCustomersByNameAsync(string name);
}
