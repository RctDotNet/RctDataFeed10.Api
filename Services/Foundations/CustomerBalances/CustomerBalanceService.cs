// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Brokers.DateTimes;
using RctDataFeed10.Api.Brokers.Loggings;
using RctDataFeed10.Api.Brokers.Storages;
using RctDataFeed10.Api.Models.Foundations.CustomerBalances;
using RctDataFeed10.Api.Models.Foundations.CustomerBalances.Exceptions;

namespace RctDataFeed10.Api.Services.Foundations.CustomerBalances;

public partial class CustomerBalanceService : ICustomerBalanceService
{
    private readonly IStorageBroker storageBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public CustomerBalanceService(
        IStorageBroker storageBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.storageBroker = storageBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<CustomerBalance> AddCustomerBalanceAsync(CustomerBalance customerBalance) =>
        TryCatch(async () =>
        {
            await ValidateCustomerBalanceOnAddAsync(customerBalance);
            return await this.storageBroker.InsertCustomerBalanceAsync(customerBalance);

        });

    public ValueTask<CustomerBalance> RetrieveCustomerBalanceByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            CustomerBalance? maybeCustomerBalance = await this.storageBroker
                .SelectCustomerBalanceByIdAsync(id) ??
                    throw new NotFoundCustomerBalanceException(
                        message: $"Customer Balance not found with Id: {id}");

            await ValidateStorageCustomerBalanceAsync(maybeCustomerBalance, id);

            return maybeCustomerBalance;
        });

    public ValueTask<IQueryable<CustomerBalance>> RetrieveAllCustomerBalancesAsync() =>
        TryCatch(async () => await this.storageBroker.SelectAllCustomerBalancesAsync());

    public ValueTask<CustomerBalance> ModifyCustomerBalanceAsync(CustomerBalance customerBalance) =>
        TryCatch(async () =>
        {
            await ValidateCustomerBalanceOnModifyAsync(customerBalance);

            CustomerBalance? maybeCustomerBalance =
                await this.storageBroker.SelectCustomerBalanceByIdAsync(customerBalance.Id) ?? throw new NotFoundCustomerBalanceException(
                    message: $"Customer Balance not found with Id: {customerBalance.Id}");

            await ValidateStorageCustomerBalanceAsync(maybeCustomerBalance, customerBalance.Id);

            await ValidateAgainstStorageCustomerBalanceOnModifyAsync(
                inputCustomerBalance: customerBalance,
                storageCustomerBalance: maybeCustomerBalance);

            return await this.storageBroker.UpdateCustomerBalanceAsync(customerBalance);
        });

    public ValueTask<CustomerBalance> RemoveCustomerBalanceByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            CustomerBalance? maybeCustomerBalance = await this.storageBroker
                .SelectCustomerBalanceByIdAsync(id) ??
                    throw new NotFoundCustomerBalanceException(
                        message: $"Customer Balance not found with Id: {id}");

            await ValidateStorageCustomerBalanceAsync(maybeCustomerBalance, id);

            return await this.storageBroker
                .DeleteCustomerBalanceAsync(maybeCustomerBalance);
        });
}

