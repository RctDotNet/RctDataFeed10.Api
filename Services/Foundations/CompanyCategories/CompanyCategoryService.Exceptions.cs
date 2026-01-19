// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using EFxceptions.Models.Exceptions;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.CompanyCategories;
using RctDataFeed10.Api.Models.Foundations.CompanyCategories.Exceptions;

using Xeptions;

namespace RctDataFeed10.Api.Services.Foundations.CompanyCategories;

public partial class CompanyCategoryService
{
    private delegate ValueTask<CompanyCategory> ReturningCompanyCategoryFunction();
    private delegate ValueTask<IQueryable<CompanyCategory>> ReturningCompanyCategoriesFunction();

    private async ValueTask<CompanyCategory> TryCatch(ReturningCompanyCategoryFunction returningCompanyCategoryFunction)
    {
        try
        {
            await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();
            return await returningCompanyCategoryFunction();
        }
        catch (NullCompanyCategoryException nullCompanyCategoryException)
        {
            throw await CreateAndLogValidationExceptionAsync(nullCompanyCategoryException);
        }
        catch (InvalidCompanyCategoryException invalidCompanyCategoryException)
        {
            throw await CreateAndLogValidationExceptionAsync(invalidCompanyCategoryException);
        }
        catch (NotFoundCompanyCategoryException notFoundCompanyCategoryException)
        {
            throw await CreateAndLogValidationExceptionAsync(notFoundCompanyCategoryException);
        }
        catch (SqlException sqlException)
        {
            var failedStorageCompanyCategoryException = new FailedStorageCompanyCategoryException(
                message: "Failed companyCategory storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageCompanyCategoryException);
        }
        catch (DuplicateKeyException duplicateKeyException)
        {
            var alreadyExistsCompanyCategoryException =
                new AlreadyExistsCompanyCategoryException(
                    message: "CompanyCategory already exists error occurred.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            throw await CreateAndLogDependencyValidationExceptionAsync(alreadyExistsCompanyCategoryException);
        }
        catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
        {
            var concurrencyGemException =
                new LockedCompanyCategoryException(
                    message: "Locked companyCategory record error occurred, please try again.",
                    innerException: dbUpdateConcurrencyException);

            throw await CreateAndLogDependencyValidationExceptionAsync(concurrencyGemException);
        }
        catch (DbUpdateException dbUpdateException)
        {
            var failedOperationCompanyCategoryException =
                new FailedOperationCompanyCategoryException(
                    message: "Failed operation companyCategory  error occurred, contact support.",
                    innerException: dbUpdateException);

            throw await CreateAndLogDependencyExceptionAsync(failedOperationCompanyCategoryException);
        }
        catch (Exception exception)
        {
            var failedServiceCompanyCategoryException =
                new FailedServiceCompanyCategoryException(
                    message: "Failed service companyCategory error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceCompanyCategoryException);
        }
    }

    private async ValueTask<IQueryable<CompanyCategory>> TryCatch(ReturningCompanyCategoriesFunction returningCompanyCategoriesFunction)
    {
        try
        {
            return await returningCompanyCategoriesFunction();
        }
        catch (SqlException sqlException)
        {
            var failedStorageCompanyCategoryException = new FailedStorageCompanyCategoryException(
                message: "Failed companyCategory storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageCompanyCategoryException);
        }
        catch (Exception exception)
        {
            var failedServiceCompanyCategoryException =
                new FailedServiceCompanyCategoryException(
                    message: "Failed service companyCategory error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceCompanyCategoryException);
        }
    }

    private async ValueTask<CompanyCategoryValidationException> CreateAndLogValidationExceptionAsync(
        Xeption exception)
    {
        var companyCategoryValidationException = new CompanyCategoryValidationException(
            message: "CompanyCategory validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(companyCategoryValidationException);

        return companyCategoryValidationException;
    }

    private async ValueTask<CompanyCategoryDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
        Xeption exception)
    {
        var companyCategoryDependencyException = new CompanyCategoryDependencyException(
            message: "CompanyCategory dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogCriticalAsync(companyCategoryDependencyException);

        return companyCategoryDependencyException;
    }

    private async ValueTask<CompanyCategoryDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
        Xeption exception)
    {
        var companyCategoryDependencyValidationException = new CompanyCategoryDependencyValidationException(
            message: "CompanyCategory dependency validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(companyCategoryDependencyValidationException);

        return companyCategoryDependencyValidationException;
    }

    private async ValueTask<CompanyCategoryDependencyException> CreateAndLogDependencyExceptionAsync(
        Xeption exception)
    {
        var companyCategoryDependencyException = new CompanyCategoryDependencyException(
            message: "CompanyCategory dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(companyCategoryDependencyException);

        return companyCategoryDependencyException;
    }

    private async ValueTask<CompanyCategoryServiceException> CreateAndLogServiceExceptionAsync(
       Xeption exception)
    {
        var companyCategoryServiceException = new CompanyCategoryServiceException(
            message: "Service error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(companyCategoryServiceException);

        return companyCategoryServiceException;
    }
}