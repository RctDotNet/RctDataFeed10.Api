// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Brokers.DateTimes;
using RctDataFeed10.Api.Brokers.Loggings;
using RctDataFeed10.Api.Brokers.Storages;
using RctDataFeed10.Api.Models.Foundations.WarpSubClasses;
using RctDataFeed10.Api.Models.Foundations.WarpSubClasses.Exceptions;

namespace RctDataFeed10.Api.Services.Foundations.WarpSubClasses;

public partial class WarpSubClassService : IWarpSubClassService
{
    private readonly IStorageBroker storageBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public WarpSubClassService(
        IStorageBroker storageBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.storageBroker = storageBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<WarpSubClass> AddWarpSubClassAsync(WarpSubClass warpSubClass) =>
        TryCatch(async () =>
        {
            await ValidateWarpSubClassOnAddAsync(warpSubClass);
            return await this.storageBroker.InsertWarpSubClassAsync(warpSubClass);

        });

    public ValueTask<WarpSubClass> RetrieveWarpSubClassByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            WarpSubClass? maybeWarpSubClass = await this.storageBroker
                .SelectWarpSubClassByIdAsync(id);

            if (maybeWarpSubClass is null)
            {
                throw new NotFoundWarpSubClassException($"WarpSubClass with id {id} not found.");
            }

            await ValidateStorageWarpSubClassAsync(maybeWarpSubClass, id);

            return maybeWarpSubClass;
        });

    public ValueTask<IQueryable<WarpSubClass>> RetrieveAllWarpSubClassesAsync() =>
        TryCatch(async () => await this.storageBroker.SelectAllWarpSubClassesAsync());

    public ValueTask<WarpSubClass> ModifyWarpSubClassAsync(WarpSubClass warpSubClass) =>
        TryCatch(async () =>
        {
            await ValidateWarpSubClassOnModifyAsync(warpSubClass);

            WarpSubClass maybeWarpSubClass =
                await this.storageBroker.SelectWarpSubClassByIdAsync(warpSubClass.Id)
                ?? throw new NotFoundWarpSubClassException(
                    $"WarpSubClass with id {warpSubClass.Id} not found.");

            await ValidateStorageWarpSubClassAsync(maybeWarpSubClass, warpSubClass.Id);

            await ValidateAgainstStorageWarpSubClassOnModifyAsync(inputWarpSubClass: warpSubClass, storageWarpSubClass: maybeWarpSubClass);

            return await this.storageBroker.UpdateWarpSubClassAsync(warpSubClass);
        });

    public ValueTask<WarpSubClass> RemoveWarpSubClassByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            WarpSubClass? maybeWarpSubClass = await this.storageBroker
                .SelectWarpSubClassByIdAsync(id);

            if (maybeWarpSubClass is null)
            {
                throw new NotFoundWarpSubClassException($"WarpSubClass with id {id} not found.");
            }

            await ValidateStorageWarpSubClassAsync(maybeWarpSubClass, id);

            return await this.storageBroker
                .DeleteWarpSubClassAsync(maybeWarpSubClass);
        });
}

