// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Brokers.DateTimes;
using RctDataFeed10.Api.Brokers.Loggings;
using RctDataFeed10.Api.Brokers.Storages;
using RctDataFeed10.Api.Models.Foundations.Statuses;
using RctDataFeed10.Api.Models.Foundations.Statuses.Exceptions;

namespace RctDataFeed10.Api.Services.Foundations.Statuses;

public partial class StatusService : IStatusService
{
    private readonly IStorageBroker storageBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public StatusService(
        IStorageBroker storageBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.storageBroker = storageBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<Status> AddStatusAsync(Status status) =>
        TryCatch(async () =>
        {
            await ValidateStatusOnAddAsync(status);
            return await this.storageBroker.InsertStatusAsync(status);

        });

    public ValueTask<Status> RetrieveStatusByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            Status? maybeStatus = await this.storageBroker
                .SelectStatusByIdAsync(id);

            if (maybeStatus is null)
            {
                throw new NotFoundStatusException($"Status with id {id} not found.");
            }

            await ValidateStorageStatusAsync(maybeStatus, id);

            return maybeStatus;
        });

    public ValueTask<IQueryable<Status>> RetrieveAllStatusesAsync() =>
        TryCatch(async () => await this.storageBroker.SelectAllStatusesAsync());

    public ValueTask<Status> ModifyStatusAsync(Status status) =>
        TryCatch(async () =>
        {
            await ValidateStatusOnModifyAsync(status);

            Status? maybeStatus =
                await this.storageBroker.SelectStatusByIdAsync(status.Id);

            if (maybeStatus is null)
            {
                throw new NotFoundStatusException($"Status with id {status.Id} not found.");
            }

            await ValidateStorageStatusAsync(maybeStatus, status.Id);
            await ValidateAgainstStorageStatusOnModifyAsync(inputStatus: status, storageStatus: maybeStatus);

            return await this.storageBroker.UpdateStatusAsync(status);
        });

    public ValueTask<Status> RemoveStatusByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            Status? maybeStatus = await this.storageBroker
                .SelectStatusByIdAsync(id);

            if (maybeStatus is null)
            {
                throw new NotFoundStatusException($"Status with id {id} not found.");
            }

            await ValidateStorageStatusAsync(maybeStatus, id);

            return await this.storageBroker
                .DeleteStatusAsync(maybeStatus);
        });
}

