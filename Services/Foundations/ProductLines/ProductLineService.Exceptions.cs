// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using EFxceptions.Models.Exceptions;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.ProductLines;
using RctDataFeed10.Api.Models.Foundations.ProductLines.Exceptions;

using Xeptions;

namespace RctDataFeed10.Api.Services.Foundations.ProductLines;

public partial class ProductLineService
{
    private delegate ValueTask<ProductLine> ReturningProductLineFunction();
    private delegate ValueTask<IQueryable<ProductLine>> ReturningProductLinesFunction();

    private async ValueTask<ProductLine> TryCatch(ReturningProductLineFunction returningProductLineFunction)
    {
        try
        {
            await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();
            return await returningProductLineFunction();
        }
        catch (NullProductLineException nullProductLineException)
        {
            throw await CreateAndLogValidationExceptionAsync(nullProductLineException);
        }
        catch (InvalidProductLineException invalidProductLineException)
        {
            throw await CreateAndLogValidationExceptionAsync(invalidProductLineException);
        }
        catch (NotFoundProductLineException notFoundProductLineException)
        {
            throw await CreateAndLogValidationExceptionAsync(notFoundProductLineException);
        }
        catch (SqlException sqlException)
        {
            var failedStorageProductLineException = new FailedStorageProductLineException(
                message: "Failed productLine storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageProductLineException);
        }
        catch (DuplicateKeyException duplicateKeyException)
        {
            var alreadyExistsProductLineException =
                new AlreadyExistsProductLineException(
                    message: "ProductLine already exists error occurred.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            throw await CreateAndLogDependencyValidationExceptionAsync(alreadyExistsProductLineException);
        }
        catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
        {
            var concurrencyGemException =
                new LockedProductLineException(
                    message: "Locked productLine record error occurred, please try again.",
                    innerException: dbUpdateConcurrencyException);

            throw await CreateAndLogDependencyValidationExceptionAsync(concurrencyGemException);
        }
        catch (DbUpdateException dbUpdateException)
        {
            var failedOperationProductLineException =
                new FailedOperationProductLineException(
                    message: "Failed operation productLine  error occurred, contact support.",
                    innerException: dbUpdateException);

            throw await CreateAndLogDependencyExceptionAsync(failedOperationProductLineException);
        }
        catch (Exception exception)
        {
            var failedServiceProductLineException =
                new FailedServiceProductLineException(
                    message: "Failed service productLine error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceProductLineException);
        }
    }

    private async ValueTask<IQueryable<ProductLine>> TryCatch(ReturningProductLinesFunction returningProductLinesFunction)
    {
        try
        {
            return await returningProductLinesFunction();
        }
        catch (SqlException sqlException)
        {
            var failedStorageProductLineException = new FailedStorageProductLineException(
                message: "Failed productLine storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageProductLineException);
        }
        catch (Exception exception)
        {
            var failedServiceProductLineException =
                new FailedServiceProductLineException(
                    message: "Failed service productLine error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceProductLineException);
        }
    }

    private async ValueTask<ProductLineValidationException> CreateAndLogValidationExceptionAsync(
        Xeption exception)
    {
        var productLineValidationException = new ProductLineValidationException(
            message: "ProductLine validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(productLineValidationException);

        return productLineValidationException;
    }

    private async ValueTask<ProductLineDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
        Xeption exception)
    {
        var productLineDependencyException = new ProductLineDependencyException(
            message: "ProductLine dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogCriticalAsync(productLineDependencyException);

        return productLineDependencyException;
    }

    private async ValueTask<ProductLineDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
        Xeption exception)
    {
        var productLineDependencyValidationException = new ProductLineDependencyValidationException(
            message: "ProductLine dependency validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(productLineDependencyValidationException);

        return productLineDependencyValidationException;
    }

    private async ValueTask<ProductLineDependencyException> CreateAndLogDependencyExceptionAsync(
        Xeption exception)
    {
        var productLineDependencyException = new ProductLineDependencyException(
            message: "ProductLine dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(productLineDependencyException);

        return productLineDependencyException;
    }

    private async ValueTask<ProductLineServiceException> CreateAndLogServiceExceptionAsync(
       Xeption exception)
    {
        var productLineServiceException = new ProductLineServiceException(
            message: "Service error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(productLineServiceException);

        return productLineServiceException;
    }
}