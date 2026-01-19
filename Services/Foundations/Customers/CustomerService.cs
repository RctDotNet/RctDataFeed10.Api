// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Brokers.DateTimes;
using RctDataFeed10.Api.Brokers.Loggings;
using RctDataFeed10.Api.Brokers.Storages;
using RctDataFeed10.Api.Models.Foundations.Customers;
using RctDataFeed10.Api.Models.Foundations.Customers.Exceptions;

namespace RctDataFeed10.Api.Services.Foundations.Customers;

public partial class CustomerService(
    IStorageBroker storageBroker,
    IDateTimeBroker dateTimeBroker,
    ILoggingBroker loggingBroker) : ICustomerService
{
    private readonly IStorageBroker storageBroker = storageBroker;
    private readonly IDateTimeBroker dateTimeBroker = dateTimeBroker;
    private readonly ILoggingBroker loggingBroker = loggingBroker;

    public ValueTask<Customer> AddCustomerAsync(Customer customer) =>
        TryCatch(async () =>
        {
            await ValidateCustomerOnAddAsync(customer);
            return await this.storageBroker.InsertCustomerAsync(customer);

        });

    public ValueTask<Customer> RetrieveCustomerByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            Customer? maybeCustomer = await this.storageBroker
                .SelectCustomerByIdAsync(id) ?? throw new NotFoundCustomerException(
                    message: $"Customer not found with Id: {id}");

            await ValidateStorageCustomerAsync(maybeCustomer, id);

            return maybeCustomer;
        });

    public ValueTask<IQueryable<Customer>> RetrieveAllCustomersAsync() =>
        TryCatch(async () => await this.storageBroker.SelectAllCustomersAsync());

    public ValueTask<Customer> ModifyCustomerAsync(Customer customer) =>
        TryCatch(async () =>
        {
            await ValidateCustomerOnModifyAsync(customer);

            Customer? maybeCustomer =
                await this.storageBroker
                    .SelectCustomerByIdAsync(customer.Id) ??
                        throw new NotFoundCustomerException(
                        message: $"Customer not found with Id: {customer.Id}");

            await ValidateStorageCustomerAsync(maybeCustomer, customer.Id);

            await ValidateAgainstStorageCustomerOnModifyAsync(
                inputCustomer: customer,
                storageCustomer: maybeCustomer);

            return await this.storageBroker.UpdateCustomerAsync(customer);
        });

    public ValueTask<Customer> RemoveCustomerByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            Customer? maybeCustomer = await this.storageBroker
                .SelectCustomerByIdAsync(id) ??
                    throw new NotFoundCustomerException(
                    message: $"Customer not found with Id: {id}");

            await ValidateStorageCustomerAsync(maybeCustomer, id);

            return await this.storageBroker
                .DeleteCustomerAsync(maybeCustomer);
        });

    public ValueTask<List<Customer>> RetrieveCustomersByNameAsync(string name) =>
         TryCatch(async () => await this.storageBroker.SelectCustomersByNameAsync(name));

}

