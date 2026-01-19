// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using EFxceptions.Models.Exceptions;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.CompanyTypes;
using RctDataFeed10.Api.Models.Foundations.CompanyTypes.Exceptions;

using Xeptions;

namespace RctDataFeed10.Api.Services.Foundations.CompanyTypes;

public partial class CompanyTypeService
{
    private delegate ValueTask<CompanyType> ReturningCompanyTypeFunction();
    private delegate ValueTask<IQueryable<CompanyType>> ReturningCompanyTypesFunction();

    private async ValueTask<CompanyType> TryCatch(ReturningCompanyTypeFunction returningCompanyTypeFunction)
    {
        try
        {
            await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();
            return await returningCompanyTypeFunction();
        }
        catch (NullCompanyTypeException nullCompanyTypeException)
        {
            throw await CreateAndLogValidationExceptionAsync(nullCompanyTypeException);
        }
        catch (InvalidCompanyTypeException invalidCompanyTypeException)
        {
            throw await CreateAndLogValidationExceptionAsync(invalidCompanyTypeException);
        }
        catch (NotFoundCompanyTypeException notFoundCompanyTypeException)
        {
            throw await CreateAndLogValidationExceptionAsync(notFoundCompanyTypeException);
        }
        catch (SqlException sqlException)
        {
            var failedStorageCompanyTypeException = new FailedStorageCompanyTypeException(
                message: "Failed companyType storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageCompanyTypeException);
        }
        catch (DuplicateKeyException duplicateKeyException)
        {
            var alreadyExistsCompanyTypeException =
                new AlreadyExistsCompanyTypeException(
                    message: "CompanyType already exists error occurred.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            throw await CreateAndLogDependencyValidationExceptionAsync(alreadyExistsCompanyTypeException);
        }
        catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
        {
            var concurrencyGemException =
                new LockedCompanyTypeException(
                    message: "Locked companyType record error occurred, please try again.",
                    innerException: dbUpdateConcurrencyException);

            throw await CreateAndLogDependencyValidationExceptionAsync(concurrencyGemException);
        }
        catch (DbUpdateException dbUpdateException)
        {
            var failedOperationCompanyTypeException =
                new FailedOperationCompanyTypeException(
                    message: "Failed operation companyType  error occurred, contact support.",
                    innerException: dbUpdateException);

            throw await CreateAndLogDependencyExceptionAsync(failedOperationCompanyTypeException);
        }
        catch (Exception exception)
        {
            var failedServiceCompanyTypeException =
                new FailedServiceCompanyTypeException(
                    message: "Failed service companyType error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceCompanyTypeException);
        }
    }

    private async ValueTask<IQueryable<CompanyType>> TryCatch(ReturningCompanyTypesFunction returningCompanyTypesFunction)
    {
        try
        {
            return await returningCompanyTypesFunction();
        }
        catch (SqlException sqlException)
        {
            var failedStorageCompanyTypeException = new FailedStorageCompanyTypeException(
                message: "Failed companyType storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageCompanyTypeException);
        }
        catch (Exception exception)
        {
            var failedServiceCompanyTypeException =
                new FailedServiceCompanyTypeException(
                    message: "Failed service companyType error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceCompanyTypeException);
        }
    }

    private async ValueTask<CompanyTypeValidationException> CreateAndLogValidationExceptionAsync(
        Xeption exception)
    {
        var companyTypeValidationException = new CompanyTypeValidationException(
            message: "CompanyType validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(companyTypeValidationException);

        return companyTypeValidationException;
    }

    private async ValueTask<CompanyTypeDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
        Xeption exception)
    {
        var companyTypeDependencyException = new CompanyTypeDependencyException(
            message: "CompanyType dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogCriticalAsync(companyTypeDependencyException);

        return companyTypeDependencyException;
    }

    private async ValueTask<CompanyTypeDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
        Xeption exception)
    {
        var companyTypeDependencyValidationException = new CompanyTypeDependencyValidationException(
            message: "CompanyType dependency validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(companyTypeDependencyValidationException);

        return companyTypeDependencyValidationException;
    }

    private async ValueTask<CompanyTypeDependencyException> CreateAndLogDependencyExceptionAsync(
        Xeption exception)
    {
        var companyTypeDependencyException = new CompanyTypeDependencyException(
            message: "CompanyType dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(companyTypeDependencyException);

        return companyTypeDependencyException;
    }

    private async ValueTask<CompanyTypeServiceException> CreateAndLogServiceExceptionAsync(
       Xeption exception)
    {
        var companyTypeServiceException = new CompanyTypeServiceException(
            message: "Service error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(companyTypeServiceException);

        return companyTypeServiceException;
    }
}