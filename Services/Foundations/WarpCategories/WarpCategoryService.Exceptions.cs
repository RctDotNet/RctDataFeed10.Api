// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using EFxceptions.Models.Exceptions;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.WarpCategories;
using RctDataFeed10.Api.Models.Foundations.WarpCategories.Exceptions;

using Xeptions;

namespace RctDataFeed10.Api.Services.Foundations.WarpCategories;

public partial class WarpCategoryService
{
    private delegate ValueTask<WarpCategory> ReturningWarpCategoryFunction();
    private delegate ValueTask<IQueryable<WarpCategory>> ReturningWarpCategoriesFunction();

    private async ValueTask<WarpCategory> TryCatch(ReturningWarpCategoryFunction returningWarpCategoryFunction)
    {
        try
        {
            await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();
            return await returningWarpCategoryFunction();
        }
        catch (NullWarpCategoryException nullWarpCategoryException)
        {
            throw await CreateAndLogValidationExceptionAsync(nullWarpCategoryException);
        }
        catch (InvalidWarpCategoryException invalidWarpCategoryException)
        {
            throw await CreateAndLogValidationExceptionAsync(invalidWarpCategoryException);
        }
        catch (NotFoundWarpCategoryException notFoundWarpCategoryException)
        {
            throw await CreateAndLogValidationExceptionAsync(notFoundWarpCategoryException);
        }
        catch (SqlException sqlException)
        {
            var failedStorageWarpCategoryException = new FailedStorageWarpCategoryException(
                message: "Failed warpCategory storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageWarpCategoryException);
        }
        catch (DuplicateKeyException duplicateKeyException)
        {
            var alreadyExistsWarpCategoryException =
                new AlreadyExistsWarpCategoryException(
                    message: "WarpCategory already exists error occurred.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            throw await CreateAndLogDependencyValidationExceptionAsync(alreadyExistsWarpCategoryException);
        }
        catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
        {
            var concurrencyGemException =
                new LockedWarpCategoryException(
                    message: "Locked warpCategory record error occurred, please try again.",
                    innerException: dbUpdateConcurrencyException);

            throw await CreateAndLogDependencyValidationExceptionAsync(concurrencyGemException);
        }
        catch (DbUpdateException dbUpdateException)
        {
            var failedOperationWarpCategoryException =
                new FailedOperationWarpCategoryException(
                    message: "Failed operation warpCategory  error occurred, contact support.",
                    innerException: dbUpdateException);

            throw await CreateAndLogDependencyExceptionAsync(failedOperationWarpCategoryException);
        }
        catch (Exception exception)
        {
            var failedServiceWarpCategoryException =
                new FailedServiceWarpCategoryException(
                    message: "Failed service warpCategory error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceWarpCategoryException);
        }
    }

    private async ValueTask<IQueryable<WarpCategory>> TryCatch(ReturningWarpCategoriesFunction returningWarpCategoriesFunction)
    {
        try
        {
            return await returningWarpCategoriesFunction();
        }
        catch (SqlException sqlException)
        {
            var failedStorageWarpCategoryException = new FailedStorageWarpCategoryException(
                message: "Failed warpCategory storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageWarpCategoryException);
        }
        catch (Exception exception)
        {
            var failedServiceWarpCategoryException =
                new FailedServiceWarpCategoryException(
                    message: "Failed service warpCategory error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceWarpCategoryException);
        }
    }

    private async ValueTask<WarpCategoryValidationException> CreateAndLogValidationExceptionAsync(
        Xeption exception)
    {
        var warpCategoryValidationException = new WarpCategoryValidationException(
            message: "WarpCategory validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(warpCategoryValidationException);

        return warpCategoryValidationException;
    }

    private async ValueTask<WarpCategoryDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
        Xeption exception)
    {
        var warpCategoryDependencyException = new WarpCategoryDependencyException(
            message: "WarpCategory dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogCriticalAsync(warpCategoryDependencyException);

        return warpCategoryDependencyException;
    }

    private async ValueTask<WarpCategoryDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
        Xeption exception)
    {
        var warpCategoryDependencyValidationException = new WarpCategoryDependencyValidationException(
            message: "WarpCategory dependency validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(warpCategoryDependencyValidationException);

        return warpCategoryDependencyValidationException;
    }

    private async ValueTask<WarpCategoryDependencyException> CreateAndLogDependencyExceptionAsync(
        Xeption exception)
    {
        var warpCategoryDependencyException = new WarpCategoryDependencyException(
            message: "WarpCategory dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(warpCategoryDependencyException);

        return warpCategoryDependencyException;
    }

    private async ValueTask<WarpCategoryServiceException> CreateAndLogServiceExceptionAsync(
       Xeption exception)
    {
        var warpCategoryServiceException = new WarpCategoryServiceException(
            message: "Service error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(warpCategoryServiceException);

        return warpCategoryServiceException;
    }
}