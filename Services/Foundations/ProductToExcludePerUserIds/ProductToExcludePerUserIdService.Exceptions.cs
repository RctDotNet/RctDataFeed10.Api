// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using EFxceptions.Models.Exceptions;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.ProductToExcludePerUserIds;
using RctDataFeed10.Api.Models.Foundations.ProductToExcludePerUserIds.Exceptions;

using Xeptions;

namespace RctDataFeed10.Api.Services.Foundations.ProductToExcludePerUserIds;

public partial class ProductToExcludePerUserIdService
{
    private delegate ValueTask<ProductToExcludePerUserId> ReturningProductToExcludePerUserIdFunction();
    private delegate ValueTask<IQueryable<ProductToExcludePerUserId>> ReturningProductToExcludePerUserIdsFunction();

    private async ValueTask<ProductToExcludePerUserId> TryCatch(ReturningProductToExcludePerUserIdFunction returningProductToExcludePerUserIdFunction)
    {
        try
        {
            await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();
            return await returningProductToExcludePerUserIdFunction();
        }
        catch (NullProductToExcludePerUserIdException nullProductToExcludePerUserIdException)
        {
            throw await CreateAndLogValidationExceptionAsync(nullProductToExcludePerUserIdException);
        }
        catch (InvalidProductToExcludePerUserIdException invalidProductToExcludePerUserIdException)
        {
            throw await CreateAndLogValidationExceptionAsync(invalidProductToExcludePerUserIdException);
        }
        catch (NotFoundProductToExcludePerUserIdException notFoundProductToExcludePerUserIdException)
        {
            throw await CreateAndLogValidationExceptionAsync(notFoundProductToExcludePerUserIdException);
        }
        catch (SqlException sqlException)
        {
            var failedStorageProductToExcludePerUserIdException = new FailedStorageProductToExcludePerUserIdException(
                message: "Failed ProductToExcludePerUserId storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageProductToExcludePerUserIdException);
        }
        catch (DuplicateKeyException duplicateKeyException)
        {
            var alreadyExistsProductToExcludePerUserIdException =
                new AlreadyExistsProductToExcludePerUserIdException(
                    message: "ProductToExcludePerUserId already exists error occurred.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            throw await CreateAndLogDependencyValidationExceptionAsync(alreadyExistsProductToExcludePerUserIdException);
        }
        catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
        {
            var concurrencyGemException =
                new LockedProductToExcludePerUserIdException(
                    message: "Locked ProductToExcludePerUserId record error occurred, please try again.",
                    innerException: dbUpdateConcurrencyException);

            throw await CreateAndLogDependencyValidationExceptionAsync(concurrencyGemException);
        }
        catch (DbUpdateException dbUpdateException)
        {
            var failedOperationProductToExcludePerUserIdException =
                new FailedOperationProductToExcludePerUserIdException(
                    message: "Failed operation ProductToExcludePerUserId  error occurred, contact support.",
                    innerException: dbUpdateException);

            throw await CreateAndLogDependencyExceptionAsync(failedOperationProductToExcludePerUserIdException);
        }
        catch (Exception exception)
        {
            var failedServiceProductToExcludePerUserIdException =
                new FailedServiceProductToExcludePerUserIdException(
                    message: "Failed service ProductToExcludePerUserId error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceProductToExcludePerUserIdException);
        }
    }

    private async ValueTask<IQueryable<ProductToExcludePerUserId>> TryCatch(ReturningProductToExcludePerUserIdsFunction returningProductToExcludePerUserIdsFunction)
    {
        try
        {
            return await returningProductToExcludePerUserIdsFunction();
        }
        catch (SqlException sqlException)
        {
            var failedStorageProductToExcludePerUserIdException = new FailedStorageProductToExcludePerUserIdException(
                message: "Failed ProductToExcludePerUserId storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageProductToExcludePerUserIdException);
        }
        catch (Exception exception)
        {
            var failedServiceProductToExcludePerUserIdException =
                new FailedServiceProductToExcludePerUserIdException(
                    message: "Failed service ProductToExcludePerUserId error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceProductToExcludePerUserIdException);
        }
    }

    private async ValueTask<ProductToExcludePerUserIdValidationException> CreateAndLogValidationExceptionAsync(
        Xeption exception)
    {
        var ProductToExcludePerUserIdValidationException = new ProductToExcludePerUserIdValidationException(
            message: "ProductToExcludePerUserId validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(ProductToExcludePerUserIdValidationException);

        return ProductToExcludePerUserIdValidationException;
    }

    private async ValueTask<ProductToExcludePerUserIdDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
        Xeption exception)
    {
        var ProductToExcludePerUserIdDependencyException = new ProductToExcludePerUserIdDependencyException(
            message: "ProductToExcludePerUserId dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogCriticalAsync(ProductToExcludePerUserIdDependencyException);

        return ProductToExcludePerUserIdDependencyException;
    }

    private async ValueTask<ProductToExcludePerUserIdDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
        Xeption exception)
    {
        var ProductToExcludePerUserIdDependencyValidationException = new ProductToExcludePerUserIdDependencyValidationException(
            message: "ProductToExcludePerUserId dependency validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(ProductToExcludePerUserIdDependencyValidationException);

        return ProductToExcludePerUserIdDependencyValidationException;
    }

    private async ValueTask<ProductToExcludePerUserIdDependencyException> CreateAndLogDependencyExceptionAsync(
        Xeption exception)
    {
        var ProductToExcludePerUserIdDependencyException = new ProductToExcludePerUserIdDependencyException(
            message: "ProductToExcludePerUserId dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(ProductToExcludePerUserIdDependencyException);

        return ProductToExcludePerUserIdDependencyException;
    }

    private async ValueTask<ProductToExcludePerUserIdServiceException> CreateAndLogServiceExceptionAsync(
       Xeption exception)
    {
        var ProductToExcludePerUserIdServiceException = new ProductToExcludePerUserIdServiceException(
            message: "Service error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(ProductToExcludePerUserIdServiceException);

        return ProductToExcludePerUserIdServiceException;
    }
}