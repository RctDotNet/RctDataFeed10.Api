// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Brokers.DateTimes;
using RctDataFeed10.Api.Brokers.Loggings;
using RctDataFeed10.Api.Brokers.Storages;
using RctDataFeed10.Api.Models.Foundations.CompanyTypes;
using RctDataFeed10.Api.Models.Foundations.CompanyTypes.Exceptions;

namespace RctDataFeed10.Api.Services.Foundations.CompanyTypes;

public partial class CompanyTypeService : ICompanyTypeService
{
    private readonly IStorageBroker storageBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public CompanyTypeService(
        IStorageBroker storageBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.storageBroker = storageBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<CompanyType> AddCompanyTypeAsync(CompanyType companyType) =>
        TryCatch(async () =>
        {
            await ValidateCompanyTypeOnAddAsync(companyType);
            return await this.storageBroker.InsertCompanyTypeAsync(companyType);

        });

    public ValueTask<CompanyType> RetrieveCompanyTypeByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            CompanyType maybeCompanyType = await this.storageBroker
                .SelectCompanyTypeByIdAsync(id) ??
                    throw new NotFoundCompanyTypeException($"CompanyType with id {id} not found.");

            await ValidateStorageCompanyTypeAsync(maybeCompanyType, id);

            return maybeCompanyType;
        });

    public ValueTask<IQueryable<CompanyType>> RetrieveAllCompanyTypesAsync() =>
        TryCatch(async () => await this.storageBroker.SelectAllCompanyTypesAsync());

    public ValueTask<CompanyType> ModifyCompanyTypeAsync(CompanyType companyType) =>
        TryCatch(async () =>
        {
            await ValidateCompanyTypeOnModifyAsync(companyType);

            CompanyType maybeCompanyType =
                await this.storageBroker
                .SelectCompanyTypeByIdAsync(companyType.Id) ??
                    throw new NotFoundCompanyTypeException($"CompanyType with id {companyType.Id} not found.");

            await ValidateStorageCompanyTypeAsync(maybeCompanyType, companyType.Id);

            await ValidateAgainstStorageCompanyTypeOnModifyAsync(
                inputCompanyType: companyType,
                storageCompanyType: maybeCompanyType);

            return await this.storageBroker.UpdateCompanyTypeAsync(companyType);
        });

    public ValueTask<CompanyType> RemoveCompanyTypeByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            CompanyType maybeCompanyType = await this.storageBroker
                .SelectCompanyTypeByIdAsync(id) ??
                    throw new NotFoundCompanyTypeException($"CompanyType with id {id} not found.");

            await ValidateStorageCompanyTypeAsync(maybeCompanyType, id);

            return await this.storageBroker
                .DeleteCompanyTypeAsync(maybeCompanyType);
        });
}

