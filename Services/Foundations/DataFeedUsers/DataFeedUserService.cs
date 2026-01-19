// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Brokers.DateTimes;
using RctDataFeed10.Api.Brokers.Loggings;
using RctDataFeed10.Api.Brokers.Storages;
using RctDataFeed10.Api.Models.Foundations.DataFeedUsers;

namespace RctDataFeed10.Api.Services.Foundations.DataFeedUsers;

public partial class DataFeedUserService : IDataFeedUserService
{
    private readonly IStorageBroker storageBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public DataFeedUserService(
        IStorageBroker storageBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.storageBroker = storageBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<DataFeedUser> AddDataFeedUserAsync(DataFeedUser DataFeedUser) =>
        TryCatch(async () =>
        {
            await ValidateDataFeedUserOnAddAsync(DataFeedUser);
            return await this.storageBroker.InsertDataFeedUserAsync(DataFeedUser);

        });

    public ValueTask<DataFeedUser> RetrieveDataFeedUserByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            DataFeedUser maybeDataFeedUser = await this.storageBroker
                .SelectDataFeedUserByIdAsync(id);

            await ValidateStorageDataFeedUserAsync(maybeDataFeedUser, id);

            return maybeDataFeedUser;
        });

    public ValueTask<IQueryable<DataFeedUser>> RetrieveAllDataFeedUsersAsync() =>
        TryCatch(async () => await this.storageBroker.SelectAllDataFeedUsersAsync());

    public ValueTask<DataFeedUser> ModifyDataFeedUserAsync(DataFeedUser DataFeedUser) =>
                TryCatch(async () =>
                {
                    await ValidateDataFeedUserOnModifyAsync(DataFeedUser);

                    DataFeedUser maybeDataFeedUser =
                        await this.storageBroker.SelectDataFeedUserByIdAsync(DataFeedUser.Id);

                    await ValidateStorageDataFeedUserAsync(maybeDataFeedUser, DataFeedUser.Id);
                    await ValidateAgainstStorageDataFeedUserOnModifyAsync(inputDataFeedUser: DataFeedUser, storageDataFeedUser: maybeDataFeedUser);

                    return await this.storageBroker.UpdateDataFeedUserAsync(DataFeedUser);
                });

    public ValueTask<DataFeedUser> RemoveDataFeedUserByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            DataFeedUser maybeDataFeedUser = await this.storageBroker
                .SelectDataFeedUserByIdAsync(id);

            await ValidateStorageDataFeedUserAsync(maybeDataFeedUser, id);

            return await this.storageBroker
                .DeleteDataFeedUserAsync(maybeDataFeedUser);
        });
}

