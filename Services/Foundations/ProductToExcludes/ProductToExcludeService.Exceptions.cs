// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using EFxceptions.Models.Exceptions;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.ProductToExcludes;
using RctDataFeed10.Api.Models.Foundations.ProductToExcludes.Exceptions;

using Xeptions;

namespace RctDataFeed10.Api.Services.Foundations.ProductToExcludes;

public partial class ProductToExcludeService
{
    private delegate ValueTask<ProductToExclude> ReturningProductToExcludeFunction();
    private delegate ValueTask<IQueryable<ProductToExclude>> ReturningProductToExcludesFunction();

    private async ValueTask<ProductToExclude> TryCatch(ReturningProductToExcludeFunction returningProductToExcludeFunction)
    {
        try
        {
            await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();
            return await returningProductToExcludeFunction();
        }
        catch (NullProductToExcludeException nullProductToExcludeException)
        {
            throw await CreateAndLogValidationExceptionAsync(nullProductToExcludeException);
        }
        catch (InvalidProductToExcludeException invalidProductToExcludeException)
        {
            throw await CreateAndLogValidationExceptionAsync(invalidProductToExcludeException);
        }
        catch (NotFoundProductToExcludeException notFoundProductToExcludeException)
        {
            throw await CreateAndLogValidationExceptionAsync(notFoundProductToExcludeException);
        }
        catch (SqlException sqlException)
        {
            var failedStorageProductToExcludeException = new FailedStorageProductToExcludeException(
                message: "Failed ProductToExclude storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageProductToExcludeException);
        }
        catch (DuplicateKeyException duplicateKeyException)
        {
            var alreadyExistsProductToExcludeException =
                new AlreadyExistsProductToExcludeException(
                    message: "ProductToExclude already exists error occurred.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            throw await CreateAndLogDependencyValidationExceptionAsync(alreadyExistsProductToExcludeException);
        }
        catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
        {
            var concurrencyGemException =
                new LockedProductToExcludeException(
                    message: "Locked ProductToExclude record error occurred, please try again.",
                    innerException: dbUpdateConcurrencyException);

            throw await CreateAndLogDependencyValidationExceptionAsync(concurrencyGemException);
        }
        catch (DbUpdateException dbUpdateException)
        {
            var failedOperationProductToExcludeException =
                new FailedOperationProductToExcludeException(
                    message: "Failed operation ProductToExclude  error occurred, contact support.",
                    innerException: dbUpdateException);

            throw await CreateAndLogDependencyExceptionAsync(failedOperationProductToExcludeException);
        }
        catch (Exception exception)
        {
            var failedServiceProductToExcludeException =
                new FailedServiceProductToExcludeException(
                    message: "Failed service ProductToExclude error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceProductToExcludeException);
        }
    }

    private async ValueTask<IQueryable<ProductToExclude>> TryCatch(ReturningProductToExcludesFunction returningProductToExcludesFunction)
    {
        try
        {
            return await returningProductToExcludesFunction();
        }
        catch (SqlException sqlException)
        {
            var failedStorageProductToExcludeException = new FailedStorageProductToExcludeException(
                message: "Failed ProductToExclude storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageProductToExcludeException);
        }
        catch (Exception exception)
        {
            var failedServiceProductToExcludeException =
                new FailedServiceProductToExcludeException(
                    message: "Failed service ProductToExclude error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceProductToExcludeException);
        }
    }

    private async ValueTask<ProductToExcludeValidationException> CreateAndLogValidationExceptionAsync(
        Xeption exception)
    {
        var ProductToExcludeValidationException = new ProductToExcludeValidationException(
            message: "ProductToExclude validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(ProductToExcludeValidationException);

        return ProductToExcludeValidationException;
    }

    private async ValueTask<ProductToExcludeDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
        Xeption exception)
    {
        var ProductToExcludeDependencyException = new ProductToExcludeDependencyException(
            message: "ProductToExclude dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogCriticalAsync(ProductToExcludeDependencyException);

        return ProductToExcludeDependencyException;
    }

    private async ValueTask<ProductToExcludeDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
        Xeption exception)
    {
        var ProductToExcludeDependencyValidationException = new ProductToExcludeDependencyValidationException(
            message: "ProductToExclude dependency validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(ProductToExcludeDependencyValidationException);

        return ProductToExcludeDependencyValidationException;
    }

    private async ValueTask<ProductToExcludeDependencyException> CreateAndLogDependencyExceptionAsync(
        Xeption exception)
    {
        var ProductToExcludeDependencyException = new ProductToExcludeDependencyException(
            message: "ProductToExclude dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(ProductToExcludeDependencyException);

        return ProductToExcludeDependencyException;
    }

    private async ValueTask<ProductToExcludeServiceException> CreateAndLogServiceExceptionAsync(
       Xeption exception)
    {
        var ProductToExcludeServiceException = new ProductToExcludeServiceException(
            message: "Service error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(ProductToExcludeServiceException);

        return ProductToExcludeServiceException;
    }
}