// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using EFxceptions.Models.Exceptions;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.SubCategories;
using RctDataFeed10.Api.Models.Foundations.SubCategories.Exceptions;

using Xeptions;

namespace RctDataFeed10.Api.Services.Foundations.SubCategories;

public partial class SubCategoryService
{
    private delegate ValueTask<SubCategory> ReturningSubCategoryFunction();
    private delegate ValueTask<IQueryable<SubCategory>> ReturningSubCategoriesFunction();

    private async ValueTask<SubCategory> TryCatch(ReturningSubCategoryFunction returningSubCategoryFunction)
    {
        try
        {
            await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();
            return await returningSubCategoryFunction();
        }
        catch (NullSubCategoryException nullSubCategoryException)
        {
            throw await CreateAndLogValidationExceptionAsync(nullSubCategoryException);
        }
        catch (InvalidSubCategoryException invalidSubCategoryException)
        {
            throw await CreateAndLogValidationExceptionAsync(invalidSubCategoryException);
        }
        catch (NotFoundSubCategoryException notFoundSubCategoryException)
        {
            throw await CreateAndLogValidationExceptionAsync(notFoundSubCategoryException);
        }
        catch (SqlException sqlException)
        {
            var failedStorageSubCategoryException = new FailedStorageSubCategoryException(
                message: "Failed subCategory storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageSubCategoryException);
        }
        catch (DuplicateKeyException duplicateKeyException)
        {
            var alreadyExistsSubCategoryException =
                new AlreadyExistsSubCategoryException(
                    message: "SubCategory already exists error occurred.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            throw await CreateAndLogDependencyValidationExceptionAsync(alreadyExistsSubCategoryException);
        }
        catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
        {
            var concurrencyGemException =
                new LockedSubCategoryException(
                    message: "Locked subCategory record error occurred, please try again.",
                    innerException: dbUpdateConcurrencyException);

            throw await CreateAndLogDependencyValidationExceptionAsync(concurrencyGemException);
        }
        catch (DbUpdateException dbUpdateException)
        {
            var failedOperationSubCategoryException =
                new FailedOperationSubCategoryException(
                    message: "Failed operation subCategory  error occurred, contact support.",
                    innerException: dbUpdateException);

            throw await CreateAndLogDependencyExceptionAsync(failedOperationSubCategoryException);
        }
        catch (Exception exception)
        {
            var failedServiceSubCategoryException =
                new FailedServiceSubCategoryException(
                    message: "Failed service subCategory error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceSubCategoryException);
        }
    }

    private async ValueTask<IQueryable<SubCategory>> TryCatch(ReturningSubCategoriesFunction returningSubCategoriesFunction)
    {
        try
        {
            return await returningSubCategoriesFunction();
        }
        catch (SqlException sqlException)
        {
            var failedStorageSubCategoryException = new FailedStorageSubCategoryException(
                message: "Failed subCategory storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageSubCategoryException);
        }
        catch (Exception exception)
        {
            var failedServiceSubCategoryException =
                new FailedServiceSubCategoryException(
                    message: "Failed service subCategory error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceSubCategoryException);
        }
    }

    private async ValueTask<SubCategoryValidationException> CreateAndLogValidationExceptionAsync(
        Xeption exception)
    {
        var subCategoryValidationException = new SubCategoryValidationException(
            message: "SubCategory validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(subCategoryValidationException);

        return subCategoryValidationException;
    }

    private async ValueTask<SubCategoryDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
        Xeption exception)
    {
        var subCategoryDependencyException = new SubCategoryDependencyException(
            message: "SubCategory dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogCriticalAsync(subCategoryDependencyException);

        return subCategoryDependencyException;
    }

    private async ValueTask<SubCategoryDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
        Xeption exception)
    {
        var subCategoryDependencyValidationException = new SubCategoryDependencyValidationException(
            message: "SubCategory dependency validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(subCategoryDependencyValidationException);

        return subCategoryDependencyValidationException;
    }

    private async ValueTask<SubCategoryDependencyException> CreateAndLogDependencyExceptionAsync(
        Xeption exception)
    {
        var subCategoryDependencyException = new SubCategoryDependencyException(
            message: "SubCategory dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(subCategoryDependencyException);

        return subCategoryDependencyException;
    }

    private async ValueTask<SubCategoryServiceException> CreateAndLogServiceExceptionAsync(
       Xeption exception)
    {
        var subCategoryServiceException = new SubCategoryServiceException(
            message: "Service error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(subCategoryServiceException);

        return subCategoryServiceException;
    }
}