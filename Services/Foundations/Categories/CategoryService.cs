// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Brokers.DateTimes;
using RctDataFeed10.Api.Brokers.Loggings;
using RctDataFeed10.Api.Brokers.Storages;
using RctDataFeed10.Api.Models.Foundations.Categories;
using RctDataFeed10.Api.Models.Foundations.Categories.Exceptions;

namespace RctDataFeed10.Api.Services.Foundations.Categories;

public partial class CategoryService : ICategoryService
{
    private readonly IStorageBroker storageBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public CategoryService(
        IStorageBroker storageBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.storageBroker = storageBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<Category> AddCategoryAsync(Category category) =>
        TryCatch(async () =>
        {
            await ValidateCategoryOnAddAsync(category);
            return await this.storageBroker.InsertCategoryAsync(category);

        });

    public ValueTask<Category> RetrieveCategoryByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            Category? maybeCategory = await this.storageBroker
                .SelectCategoryByIdAsync(id) ??
                    throw new NotFoundCategoryException(
                    message: $"Category not found with Id: {id}");

            await ValidateStorageCategoryAsync(maybeCategory, id);

            return maybeCategory;
        });

    public ValueTask<IQueryable<Category>> RetrieveAllCategoriesAsync() =>
        TryCatch(async () => await this.storageBroker.SelectAllCategoriesAsync());

    public ValueTask<Category> ModifyCategoryAsync(Category category) =>
                TryCatch(async () =>
                {
                    await ValidateCategoryOnModifyAsync(category);

                    Category? maybeCategory =
                        await this.storageBroker.SelectCategoryByIdAsync(category.Id) ??
                            throw new NotFoundCategoryException(
                            message: $"Category not found with Id: {category.Id}");

                    await ValidateStorageCategoryAsync(maybeCategory, category.Id);

                    await ValidateAgainstStorageCategoryOnModifyAsync(
                        inputCategory: category,
                        storageCategory: maybeCategory);

                    return await this.storageBroker.UpdateCategoryAsync(category);
                });

    public ValueTask<Category> RemoveCategoryByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            Category? maybeCategory = await this.storageBroker
                .SelectCategoryByIdAsync(id) ??
                    throw new NotFoundCategoryException(
                    message: $"Category not found with Id: {id}");

            await ValidateStorageCategoryAsync(maybeCategory, id);

            return await this.storageBroker
                .DeleteCategoryAsync(maybeCategory);
        });
}

