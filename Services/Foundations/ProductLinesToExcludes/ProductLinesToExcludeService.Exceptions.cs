// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using EFxceptions.Models.Exceptions;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.ProductLinesToExcludes;
using RctDataFeed10.Api.Models.Foundations.ProductLinesToExcludes.Exceptions;

using Xeptions;

namespace RctDataFeed10.Api.Services.Foundations.ProductLinesToExcludes;

public partial class ProductLinesToExcludeService
{
    private delegate ValueTask<ProductLinesToExclude> ReturningProductLinesToExcludeFunction();
    private delegate ValueTask<IQueryable<ProductLinesToExclude>> ReturningProductLinesToExcludesFunction();

    private async ValueTask<ProductLinesToExclude> TryCatch(ReturningProductLinesToExcludeFunction returningProductLinesToExcludeFunction)
    {
        try
        {
            await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();
            return await returningProductLinesToExcludeFunction();
        }
        catch (NullProductLinesToExcludeException nullProductLinesToExcludeException)
        {
            throw await CreateAndLogValidationExceptionAsync(nullProductLinesToExcludeException);
        }
        catch (InvalidProductLinesToExcludeException invalidProductLinesToExcludeException)
        {
            throw await CreateAndLogValidationExceptionAsync(invalidProductLinesToExcludeException);
        }
        catch (NotFoundProductLinesToExcludeException notFoundProductLinesToExcludeException)
        {
            throw await CreateAndLogValidationExceptionAsync(notFoundProductLinesToExcludeException);
        }
        catch (SqlException sqlException)
        {
            var failedStorageProductLinesToExcludeException = new FailedStorageProductLinesToExcludeException(
                message: "Failed ProductLinesToExclude storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageProductLinesToExcludeException);
        }
        catch (DuplicateKeyException duplicateKeyException)
        {
            var alreadyExistsProductLinesToExcludeException =
                new AlreadyExistsProductLinesToExcludeException(
                    message: "ProductLinesToExclude already exists error occurred.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            throw await CreateAndLogDependencyValidationExceptionAsync(alreadyExistsProductLinesToExcludeException);
        }
        catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
        {
            var concurrencyGemException =
                new LockedProductLinesToExcludeException(
                    message: "Locked ProductLinesToExclude record error occurred, please try again.",
                    innerException: dbUpdateConcurrencyException);

            throw await CreateAndLogDependencyValidationExceptionAsync(concurrencyGemException);
        }
        catch (DbUpdateException dbUpdateException)
        {
            var failedOperationProductLinesToExcludeException =
                new FailedOperationProductLinesToExcludeException(
                    message: "Failed operation ProductLinesToExclude  error occurred, contact support.",
                    innerException: dbUpdateException);

            throw await CreateAndLogDependencyExceptionAsync(failedOperationProductLinesToExcludeException);
        }
        catch (Exception exception)
        {
            var failedServiceProductLinesToExcludeException =
                new FailedServiceProductLinesToExcludeException(
                    message: "Failed service ProductLinesToExclude error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceProductLinesToExcludeException);
        }
    }

    private async ValueTask<IQueryable<ProductLinesToExclude>> TryCatch(ReturningProductLinesToExcludesFunction returningProductLinesToExcludesFunction)
    {
        try
        {
            return await returningProductLinesToExcludesFunction();
        }
        catch (SqlException sqlException)
        {
            var failedStorageProductLinesToExcludeException = new FailedStorageProductLinesToExcludeException(
                message: "Failed ProductLinesToExclude storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageProductLinesToExcludeException);
        }
        catch (Exception exception)
        {
            var failedServiceProductLinesToExcludeException =
                new FailedServiceProductLinesToExcludeException(
                    message: "Failed service ProductLinesToExclude error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceProductLinesToExcludeException);
        }
    }

    private async ValueTask<ProductLinesToExcludeValidationException> CreateAndLogValidationExceptionAsync(
        Xeption exception)
    {
        var ProductLinesToExcludeValidationException = new ProductLinesToExcludeValidationException(
            message: "ProductLinesToExclude validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(ProductLinesToExcludeValidationException);

        return ProductLinesToExcludeValidationException;
    }

    private async ValueTask<ProductLinesToExcludeDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
        Xeption exception)
    {
        var ProductLinesToExcludeDependencyException = new ProductLinesToExcludeDependencyException(
            message: "ProductLinesToExclude dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogCriticalAsync(ProductLinesToExcludeDependencyException);

        return ProductLinesToExcludeDependencyException;
    }

    private async ValueTask<ProductLinesToExcludeDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
        Xeption exception)
    {
        var ProductLinesToExcludeDependencyValidationException = new ProductLinesToExcludeDependencyValidationException(
            message: "ProductLinesToExclude dependency validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(ProductLinesToExcludeDependencyValidationException);

        return ProductLinesToExcludeDependencyValidationException;
    }

    private async ValueTask<ProductLinesToExcludeDependencyException> CreateAndLogDependencyExceptionAsync(
        Xeption exception)
    {
        var ProductLinesToExcludeDependencyException = new ProductLinesToExcludeDependencyException(
            message: "ProductLinesToExclude dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(ProductLinesToExcludeDependencyException);

        return ProductLinesToExcludeDependencyException;
    }

    private async ValueTask<ProductLinesToExcludeServiceException> CreateAndLogServiceExceptionAsync(
       Xeption exception)
    {
        var ProductLinesToExcludeServiceException = new ProductLinesToExcludeServiceException(
            message: "Service error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(ProductLinesToExcludeServiceException);

        return ProductLinesToExcludeServiceException;
    }
}