// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Brokers.DateTimes;
using RctDataFeed10.Api.Brokers.Loggings;
using RctDataFeed10.Api.Brokers.Storages;
using RctDataFeed10.Api.Models.Foundations.SubCategories;
using RctDataFeed10.Api.Models.Foundations.SubCategories.Exceptions;

namespace RctDataFeed10.Api.Services.Foundations.SubCategories;

public partial class SubCategoryService : ISubCategoryService
{
    private readonly IStorageBroker storageBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public SubCategoryService(
        IStorageBroker storageBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.storageBroker = storageBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<SubCategory> AddSubCategoryAsync(SubCategory subCategory) =>
        TryCatch(async () =>
        {
            await ValidateSubCategoryOnAddAsync(subCategory);
            return await this.storageBroker.InsertSubCategoryAsync(subCategory);

        });

    public ValueTask<SubCategory> RetrieveSubCategoryByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            SubCategory? maybeSubCategory = await this.storageBroker
                .SelectSubCategoryByIdAsync(id);

            if (maybeSubCategory is null)
            {
                throw new NotFoundSubCategoryException($"SubCategory with id {id} not found.");
            }

            await ValidateStorageSubCategoryAsync(maybeSubCategory, id);

            return maybeSubCategory;
        });

    public ValueTask<IQueryable<SubCategory>> RetrieveAllSubCategoriesAsync() =>
        TryCatch(async () => await this.storageBroker.SelectAllSubCategoriesAsync());

    public ValueTask<SubCategory> ModifySubCategoryAsync(SubCategory subCategory) =>
        TryCatch(async () =>
        {
            await ValidateSubCategoryOnModifyAsync(subCategory);

            SubCategory? maybeSubCategory =
                await this.storageBroker.SelectSubCategoryByIdAsync(subCategory.Id);

            if (maybeSubCategory is null)
            {
                throw new NotFoundSubCategoryException($"SubCategory with id {subCategory.Id} not found.");
            }

            await ValidateStorageSubCategoryAsync(maybeSubCategory, subCategory.Id);

            await ValidateAgainstStorageSubCategoryOnModifyAsync(
                inputSubCategory: subCategory,
                storageSubCategory: maybeSubCategory);

            return await this.storageBroker.UpdateSubCategoryAsync(subCategory);
        });

    public ValueTask<SubCategory> RemoveSubCategoryByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            SubCategory? maybeSubCategory = await this.storageBroker
                .SelectSubCategoryByIdAsync(id);

            if (maybeSubCategory is null)
            {
                throw new NotFoundSubCategoryException($"SubCategory with id {id} not found.");
            }

            await ValidateStorageSubCategoryAsync(maybeSubCategory, id);

            return await this.storageBroker
                .DeleteSubCategoryAsync(maybeSubCategory);
        });
}

