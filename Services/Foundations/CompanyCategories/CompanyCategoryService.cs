// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Brokers.DateTimes;
using RctDataFeed10.Api.Brokers.Loggings;
using RctDataFeed10.Api.Brokers.Storages;
using RctDataFeed10.Api.Models.Foundations.CompanyCategories;

namespace RctDataFeed10.Api.Services.Foundations.CompanyCategories;

public partial class CompanyCategoryService : ICompanyCategoryService
{
    private readonly IStorageBroker storageBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public CompanyCategoryService(
        IStorageBroker storageBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.storageBroker = storageBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<CompanyCategory> AddCompanyCategoryAsync(CompanyCategory companyCategory) =>
        TryCatch(async () =>
        {
            await ValidateCompanyCategoryOnAddAsync(companyCategory);
            return await this.storageBroker.InsertCompanyCategoryAsync(companyCategory);

        });

    public ValueTask<CompanyCategory> RetrieveCompanyCategoryByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            CompanyCategory? maybeCompanyCategory = await this.storageBroker
                .SelectCompanyCategoryByIdAsync(id);

            await ValidateStorageCompanyCategoryAsync(maybeCompanyCategory, id);

            return maybeCompanyCategory!;
        });

    public ValueTask<IQueryable<CompanyCategory>> RetrieveAllCompanyCategoriesAsync() =>
        TryCatch(async () => await this.storageBroker.SelectAllCompanyCategoriesAsync());

    public ValueTask<CompanyCategory> ModifyCompanyCategoryAsync(CompanyCategory companyCategory) =>
            TryCatch(async () =>
            {
                await ValidateCompanyCategoryOnModifyAsync(companyCategory);

                CompanyCategory? maybeCompanyCategory =
                    await this.storageBroker.SelectCompanyCategoryByIdAsync(companyCategory.Id);

                await ValidateStorageCompanyCategoryAsync(maybeCompanyCategory, companyCategory.Id);
                await ValidateAgainstStorageCompanyCategoryOnModifyAsync(inputCompanyCategory: companyCategory, storageCompanyCategory: maybeCompanyCategory!);

                return await this.storageBroker.UpdateCompanyCategoryAsync(companyCategory);
            });

    public ValueTask<CompanyCategory> RemoveCompanyCategoryByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            CompanyCategory? maybeCompanyCategory = await this.storageBroker
                .SelectCompanyCategoryByIdAsync(id);

            await ValidateStorageCompanyCategoryAsync(maybeCompanyCategory, id);

            return await this.storageBroker.DeleteCompanyCategoryAsync(maybeCompanyCategory!);
        });
}

