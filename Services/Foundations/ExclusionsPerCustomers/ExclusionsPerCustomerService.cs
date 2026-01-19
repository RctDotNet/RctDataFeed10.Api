// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Brokers.DateTimes;
using RctDataFeed10.Api.Brokers.Loggings;
using RctDataFeed10.Api.Brokers.Storages;
using RctDataFeed10.Api.Models.Foundations.ExclusionsPerCustomers;

namespace RctDataFeed10.Api.Services.Foundations.ExclusionsPerCustomers;

public partial class ExclusionsPerCustomerService : IExclusionsPerCustomerService
{
    private readonly IStorageBroker storageBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public ExclusionsPerCustomerService(
        IStorageBroker storageBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.storageBroker = storageBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<ExclusionsPerCustomer> AddExclusionsPerCustomerAsync(ExclusionsPerCustomer ExclusionsPerCustomer) =>
        TryCatch(async () =>
        {
            await ValidateExclusionsPerCustomerOnAddAsync(ExclusionsPerCustomer);
            return await this.storageBroker.InsertExclusionsPerCustomerAsync(ExclusionsPerCustomer);

        });

    public ValueTask<ExclusionsPerCustomer> RetrieveExclusionsPerCustomerByIdAsync(int id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            ExclusionsPerCustomer maybeExclusionsPerCustomer = await this.storageBroker
                .SelectExclusionsPerCustomerByIdAsync(id);

            await ValidateStorageExclusionsPerCustomerAsync(maybeExclusionsPerCustomer, id);

            return maybeExclusionsPerCustomer;
        });

    public ValueTask<IQueryable<ExclusionsPerCustomer>> RetrieveAllExclusionsPerCustomersAsync() =>
        TryCatch(async () => await this.storageBroker.SelectAllExclusionsPerCustomersAsync());

    public ValueTask<ExclusionsPerCustomer> ModifyExclusionsPerCustomerAsync(ExclusionsPerCustomer ExclusionsPerCustomer) =>
                TryCatch(async () =>
                {
                    await ValidateExclusionsPerCustomerOnModifyAsync(ExclusionsPerCustomer);

                    ExclusionsPerCustomer maybeExclusionsPerCustomer =
                        await this.storageBroker.SelectExclusionsPerCustomerByIdAsync(ExclusionsPerCustomer.Id);

                    await ValidateStorageExclusionsPerCustomerAsync(maybeExclusionsPerCustomer, ExclusionsPerCustomer.Id);
                    await ValidateAgainstStorageExclusionsPerCustomerOnModifyAsync(inputExclusionsPerCustomer: ExclusionsPerCustomer, storageExclusionsPerCustomer: maybeExclusionsPerCustomer);

                    return await this.storageBroker.UpdateExclusionsPerCustomerAsync(ExclusionsPerCustomer);
                });

    public ValueTask<ExclusionsPerCustomer> RemoveExclusionsPerCustomerByIdAsync(int id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            ExclusionsPerCustomer maybeExclusionsPerCustomer = await this.storageBroker
                .SelectExclusionsPerCustomerByIdAsync(id);

            await ValidateStorageExclusionsPerCustomerAsync(maybeExclusionsPerCustomer, id);

            return await this.storageBroker
                .DeleteExclusionsPerCustomerAsync(maybeExclusionsPerCustomer);
        });
}

