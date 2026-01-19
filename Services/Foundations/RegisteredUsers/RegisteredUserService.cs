// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Brokers.DateTimes;
using RctDataFeed10.Api.Brokers.Loggings;
using RctDataFeed10.Api.Brokers.Storages;
using RctDataFeed10.Api.Models.Foundations.RegisteredUsers;

namespace RctDataFeed10.Api.Services.Foundations.RegisteredUsers;

public partial class RegisteredUserService : IRegisteredUserService
{
    private readonly IStorageBroker storageBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public RegisteredUserService(
        IStorageBroker storageBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.storageBroker = storageBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<RegisteredUser> AddRegisteredUserAsync(RegisteredUser registeredUser) =>
        TryCatch(async () =>
        {
            await ValidateRegisteredUserOnAddAsync(registeredUser);
            return await this.storageBroker.InsertRegisteredUserAsync(registeredUser);

        });

    public ValueTask<RegisteredUser> RetrieveRegisteredUserByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIDAsync(id);

            RegisteredUser? maybeRegisteredUser = await this.storageBroker
                .SelectRegisteredUserByIdAsync(id);

            await ValidateStorageRegisteredUserAsync(maybeRegisteredUser ??
                throw new NullReferenceException(), id);

            return maybeRegisteredUser!;
        });

    public ValueTask<IQueryable<RegisteredUser>> RetrieveAllRegisteredUsersAsync() =>
        TryCatch(async () => await this.storageBroker.SelectAllRegisteredUsersAsync());

    public ValueTask<RegisteredUser> ModifyRegisteredUserAsync(RegisteredUser registeredUser) =>
        TryCatch(async () =>
        {
            await ValidateRegisteredUserOnModifyAsync(registeredUser);

            RegisteredUser? maybeRegisteredUser =
                await this.storageBroker.SelectRegisteredUserByIdAsync(registeredUser.ID);

            await ValidateStorageRegisteredUserAsync(maybeRegisteredUser ?? throw new NullReferenceException(), registeredUser.ID);
            await ValidateAgainstStorageRegisteredUserOnModifyAsync(inputRegisteredUser: registeredUser, storageRegisteredUser: maybeRegisteredUser);

            return await this.storageBroker.UpdateRegisteredUserAsync(registeredUser);
        });

    public ValueTask<RegisteredUser> RemoveRegisteredUserByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIDAsync(id);

            RegisteredUser? maybeRegisteredUser = await this.storageBroker
                .SelectRegisteredUserByIdAsync(id);

            await ValidateStorageRegisteredUserAsync(maybeRegisteredUser ?? throw new NullReferenceException(), id);

            return await this.storageBroker
                .DeleteRegisteredUserAsync(maybeRegisteredUser);
        });
}

