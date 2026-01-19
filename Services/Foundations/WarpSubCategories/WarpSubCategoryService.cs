// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Brokers.DateTimes;
using RctDataFeed10.Api.Brokers.Loggings;
using RctDataFeed10.Api.Brokers.Storages;
using RctDataFeed10.Api.Models.Foundations.WarpSubCategories;
using RctDataFeed10.Api.Models.Foundations.WarpSubCategories.Exceptions;

namespace RctDataFeed10.Api.Services.Foundations.WarpSubCategories;

public partial class WarpSubCategoryService : IWarpSubCategoryService
{
    private readonly IStorageBroker storageBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public WarpSubCategoryService(
        IStorageBroker storageBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.storageBroker = storageBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<WarpSubCategory> AddWarpSubCategoryAsync(WarpSubCategory warpSubCategory) =>
        TryCatch(async () =>
        {
            await ValidateWarpSubCategoryOnAddAsync(warpSubCategory);
            return await this.storageBroker.InsertWarpSubCategoryAsync(warpSubCategory);

        });

    public ValueTask<WarpSubCategory> RetrieveWarpSubCategoryByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            WarpSubCategory? maybeWarpSubCategory = await this.storageBroker
                .SelectWarpSubCategoryByIdAsync(id);

            if (maybeWarpSubCategory is null)
            {
                throw new NotFoundWarpSubCategoryException($"WarpSubCategory with id {id} not found.");
            }

            await ValidateStorageWarpSubCategoryAsync(maybeWarpSubCategory, id);

            return maybeWarpSubCategory;
        });

    public ValueTask<IQueryable<WarpSubCategory>> RetrieveAllWarpSubCategoriesAsync() =>
        TryCatch(async () => await this.storageBroker.SelectAllWarpSubCategoriesAsync());

    public ValueTask<WarpSubCategory> ModifyWarpSubCategoryAsync(WarpSubCategory warpSubCategory) =>
        TryCatch(async () =>
        {
            await ValidateWarpSubCategoryOnModifyAsync(warpSubCategory);

            WarpSubCategory? maybeWarpSubCategory =
                await this.storageBroker.SelectWarpSubCategoryByIdAsync(warpSubCategory.Id);

            if (maybeWarpSubCategory is null)
            {
                throw new NotFoundWarpSubCategoryException(
                    $"WarpSubCategory with id {warpSubCategory.Id} not found.");
            }

            await ValidateStorageWarpSubCategoryAsync(maybeWarpSubCategory, warpSubCategory.Id);

            await ValidateAgainstStorageWarpSubCategoryOnModifyAsync(inputWarpSubCategory: warpSubCategory, storageWarpSubCategory: maybeWarpSubCategory);

            return await this.storageBroker.UpdateWarpSubCategoryAsync(warpSubCategory);
        });

    public ValueTask<WarpSubCategory> RemoveWarpSubCategoryByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            WarpSubCategory? maybeWarpSubCategory = await this.storageBroker
                .SelectWarpSubCategoryByIdAsync(id);

            if (maybeWarpSubCategory is null)
            {
                throw new NotFoundWarpSubCategoryException($"WarpSubCategory with id {id} not found.");
            }

            await ValidateStorageWarpSubCategoryAsync(maybeWarpSubCategory, id);

            return await this.storageBroker
                .DeleteWarpSubCategoryAsync(maybeWarpSubCategory);
        });
}

