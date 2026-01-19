// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using EFxceptions.Models.Exceptions;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.WarpSubCategories;
using RctDataFeed10.Api.Models.Foundations.WarpSubCategories.Exceptions;

using Xeptions;

namespace RctDataFeed10.Api.Services.Foundations.WarpSubCategories;

public partial class WarpSubCategoryService
{
    private delegate ValueTask<WarpSubCategory> ReturningWarpSubCategoryFunction();
    private delegate ValueTask<IQueryable<WarpSubCategory>> ReturningWarpSubCategoriesFunction();

    private async ValueTask<WarpSubCategory> TryCatch(ReturningWarpSubCategoryFunction returningWarpSubCategoryFunction)
    {
        try
        {
            await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();
            return await returningWarpSubCategoryFunction();
        }
        catch (NullWarpSubCategoryException nullWarpSubCategoryException)
        {
            throw await CreateAndLogValidationExceptionAsync(nullWarpSubCategoryException);
        }
        catch (InvalidWarpSubCategoryException invalidWarpSubCategoryException)
        {
            throw await CreateAndLogValidationExceptionAsync(invalidWarpSubCategoryException);
        }
        catch (NotFoundWarpSubCategoryException notFoundWarpSubCategoryException)
        {
            throw await CreateAndLogValidationExceptionAsync(notFoundWarpSubCategoryException);
        }
        catch (SqlException sqlException)
        {
            var failedStorageWarpSubCategoryException = new FailedStorageWarpSubCategoryException(
                message: "Failed warpSubCategory storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageWarpSubCategoryException);
        }
        catch (DuplicateKeyException duplicateKeyException)
        {
            var alreadyExistsWarpSubCategoryException =
                new AlreadyExistsWarpSubCategoryException(
                    message: "WarpSubCategory already exists error occurred.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            throw await CreateAndLogDependencyValidationExceptionAsync(alreadyExistsWarpSubCategoryException);
        }
        catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
        {
            var concurrencyGemException =
                new LockedWarpSubCategoryException(
                    message: "Locked warpSubCategory record error occurred, please try again.",
                    innerException: dbUpdateConcurrencyException);

            throw await CreateAndLogDependencyValidationExceptionAsync(concurrencyGemException);
        }
        catch (DbUpdateException dbUpdateException)
        {
            var failedOperationWarpSubCategoryException =
                new FailedOperationWarpSubCategoryException(
                    message: "Failed operation warpSubCategory  error occurred, contact support.",
                    innerException: dbUpdateException);

            throw await CreateAndLogDependencyExceptionAsync(failedOperationWarpSubCategoryException);
        }
        catch (Exception exception)
        {
            var failedServiceWarpSubCategoryException =
                new FailedServiceWarpSubCategoryException(
                    message: "Failed service warpSubCategory error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceWarpSubCategoryException);
        }
    }

    private async ValueTask<IQueryable<WarpSubCategory>> TryCatch(ReturningWarpSubCategoriesFunction returningWarpSubCategoriesFunction)
    {
        try
        {
            return await returningWarpSubCategoriesFunction();
        }
        catch (SqlException sqlException)
        {
            var failedStorageWarpSubCategoryException = new FailedStorageWarpSubCategoryException(
                message: "Failed warpSubCategory storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageWarpSubCategoryException);
        }
        catch (Exception exception)
        {
            var failedServiceWarpSubCategoryException =
                new FailedServiceWarpSubCategoryException(
                    message: "Failed service warpSubCategory error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceWarpSubCategoryException);
        }
    }

    private async ValueTask<WarpSubCategoryValidationException> CreateAndLogValidationExceptionAsync(
        Xeption exception)
    {
        var warpSubCategoryValidationException = new WarpSubCategoryValidationException(
            message: "WarpSubCategory validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(warpSubCategoryValidationException);

        return warpSubCategoryValidationException;
    }

    private async ValueTask<WarpSubCategoryDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
        Xeption exception)
    {
        var warpSubCategoryDependencyException = new WarpSubCategoryDependencyException(
            message: "WarpSubCategory dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogCriticalAsync(warpSubCategoryDependencyException);

        return warpSubCategoryDependencyException;
    }

    private async ValueTask<WarpSubCategoryDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
        Xeption exception)
    {
        var warpSubCategoryDependencyValidationException = new WarpSubCategoryDependencyValidationException(
            message: "WarpSubCategory dependency validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(warpSubCategoryDependencyValidationException);

        return warpSubCategoryDependencyValidationException;
    }

    private async ValueTask<WarpSubCategoryDependencyException> CreateAndLogDependencyExceptionAsync(
        Xeption exception)
    {
        var warpSubCategoryDependencyException = new WarpSubCategoryDependencyException(
            message: "WarpSubCategory dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(warpSubCategoryDependencyException);

        return warpSubCategoryDependencyException;
    }

    private async ValueTask<WarpSubCategoryServiceException> CreateAndLogServiceExceptionAsync(
       Xeption exception)
    {
        var warpSubCategoryServiceException = new WarpSubCategoryServiceException(
            message: "Service error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(warpSubCategoryServiceException);

        return warpSubCategoryServiceException;
    }
}