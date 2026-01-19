// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Brokers.DateTimes;
using RctDataFeed10.Api.Brokers.Loggings;
using RctDataFeed10.Api.Brokers.Storages;
using RctDataFeed10.Api.Models.Foundations.WarpCategories;
using RctDataFeed10.Api.Models.Foundations.WarpCategories.Exceptions;

namespace RctDataFeed10.Api.Services.Foundations.WarpCategories;

public partial class WarpCategoryService : IWarpCategoryService
{
    private readonly IStorageBroker storageBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public WarpCategoryService(
        IStorageBroker storageBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.storageBroker = storageBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<WarpCategory> AddWarpCategoryAsync(WarpCategory warpCategory) =>
        TryCatch(async () =>
        {
            await ValidateWarpCategoryOnAddAsync(warpCategory);
            return await this.storageBroker.InsertWarpCategoryAsync(warpCategory);

        });

    public ValueTask<WarpCategory> RetrieveWarpCategoryByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            WarpCategory? maybeWarpCategory = await this.storageBroker
                .SelectWarpCategoryByIdAsync(id);

            if (maybeWarpCategory is null)
            {
                throw new NotFoundWarpCategoryException(
                    $"WarpCategory with id {id} not found.");
            }

            await ValidateStorageWarpCategoryAsync(maybeWarpCategory, id);

            return maybeWarpCategory;
        });

    public ValueTask<IQueryable<WarpCategory>> RetrieveAllWarpCategoriesAsync() =>
        TryCatch(async () => await this.storageBroker.SelectAllWarpCategoriesAsync());

    public ValueTask<WarpCategory> ModifyWarpCategoryAsync(WarpCategory warpCategory) =>
        TryCatch(async () =>
        {
            await ValidateWarpCategoryOnModifyAsync(warpCategory);

            WarpCategory? maybeWarpCategory =
                await this.storageBroker.SelectWarpCategoryByIdAsync(warpCategory.Id);

            if (maybeWarpCategory is null)
            {
                throw new NotFoundWarpCategoryException(
                    $"WarpCategory with id {warpCategory.Id} not found.");
            }

            await ValidateStorageWarpCategoryAsync(maybeWarpCategory, warpCategory.Id);

            await ValidateAgainstStorageWarpCategoryOnModifyAsync(
                inputWarpCategory: warpCategory,
                storageWarpCategory: maybeWarpCategory);

            return await this.storageBroker.UpdateWarpCategoryAsync(warpCategory);
        });

    public ValueTask<WarpCategory> RemoveWarpCategoryByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            WarpCategory? maybeWarpCategory = await this.storageBroker
                .SelectWarpCategoryByIdAsync(id);

            if (maybeWarpCategory is null)
            {
                throw new NotFoundWarpCategoryException(
                    $"WarpCategory with id {id} not found.");
            }

            await ValidateStorageWarpCategoryAsync(maybeWarpCategory, id);

            return await this.storageBroker
                .DeleteWarpCategoryAsync(maybeWarpCategory);
        });
}

