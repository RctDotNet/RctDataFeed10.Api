// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.Customers;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial class StorageBroker
{
    public DbSet<Customer> Customers { get; set; }

    public async ValueTask<Customer> InsertCustomerAsync(Customer customer) =>
        await InsertAsync(customer);

    public async ValueTask<IQueryable<Customer>> SelectAllCustomersAsync() =>
        await SelectAllAsync<Customer>();

    public async ValueTask<Customer?> SelectCustomerByIdAsync(Guid id) =>
        await SelectAsync<Customer>(id);

    public async ValueTask<Customer> UpdateCustomerAsync(Customer customer) =>
        await UpdateAsync(customer);

    public async ValueTask<Customer> DeleteCustomerAsync(Customer customer) =>
        await DeleteAsync(customer);

    private static readonly Guid ActiveCustomerStatusId =
        Guid.Parse("6CFBB723-25F6-4A14-9F4E-5D0B10E91E45");

    public async ValueTask<List<Customer>> SelectCustomersByNameAsync(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name search term cannot be empty", nameof(name));

        return await this.Customers
            .Where(c => c.StatusId == ActiveCustomerStatusId &&
                    (EF.Functions.Like(c.AccountNumber.ToLower(), $"%{name.ToLower()}%") ||
                     EF.Functions.Like(c.RegisteredName.ToLower(), $"%{name.ToLower()}%")))
            .ToListAsync();
    }
}
