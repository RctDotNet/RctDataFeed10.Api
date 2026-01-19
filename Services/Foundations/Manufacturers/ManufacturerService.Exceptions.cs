// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using EFxceptions.Models.Exceptions;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.Manufacturers;
using RctDataFeed10.Api.Models.Foundations.Manufacturers.Exceptions;

using Xeptions;

namespace RctDataFeed10.Api.Services.Foundations.Manufacturers;

public partial class ManufacturerService
{
    private delegate ValueTask<Manufacturer> ReturningManufacturerFunction();
    private delegate ValueTask<IQueryable<Manufacturer>> ReturningManufacturersFunction();

    private async ValueTask<Manufacturer> TryCatch(ReturningManufacturerFunction returningManufacturerFunction)
    {
        try
        {
            await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();
            return await returningManufacturerFunction();
        }
        catch (NullManufacturerException nullManufacturerException)
        {
            throw await CreateAndLogValidationExceptionAsync(nullManufacturerException);
        }
        catch (InvalidManufacturerException invalidManufacturerException)
        {
            throw await CreateAndLogValidationExceptionAsync(invalidManufacturerException);
        }
        catch (NotFoundManufacturerException notFoundManufacturerException)
        {
            throw await CreateAndLogValidationExceptionAsync(notFoundManufacturerException);
        }
        catch (SqlException sqlException)
        {
            var failedStorageManufacturerException = new FailedStorageManufacturerException(
                message: "Failed manufacturer storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageManufacturerException);
        }
        catch (DuplicateKeyException duplicateKeyException)
        {
            var alreadyExistsManufacturerException =
                new AlreadyExistsManufacturerException(
                    message: "Manufacturer already exists error occurred.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            throw await CreateAndLogDependencyValidationExceptionAsync(alreadyExistsManufacturerException);
        }
        catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
        {
            var concurrencyGemException =
                new LockedManufacturerException(
                    message: "Locked manufacturer record error occurred, please try again.",
                    innerException: dbUpdateConcurrencyException);

            throw await CreateAndLogDependencyValidationExceptionAsync(concurrencyGemException);
        }
        catch (DbUpdateException dbUpdateException)
        {
            var failedOperationManufacturerException =
                new FailedOperationManufacturerException(
                    message: "Failed operation manufacturer  error occurred, contact support.",
                    innerException: dbUpdateException);

            throw await CreateAndLogDependencyExceptionAsync(failedOperationManufacturerException);
        }
        catch (Exception exception)
        {
            var failedServiceManufacturerException =
                new FailedServiceManufacturerException(
                    message: "Failed service manufacturer error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceManufacturerException);
        }
    }

    private async ValueTask<IQueryable<Manufacturer>> TryCatch(ReturningManufacturersFunction returningManufacturersFunction)
    {
        try
        {
            return await returningManufacturersFunction();
        }
        catch (SqlException sqlException)
        {
            var failedStorageManufacturerException = new FailedStorageManufacturerException(
                message: "Failed manufacturer storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageManufacturerException);
        }
        catch (Exception exception)
        {
            var failedServiceManufacturerException =
                new FailedServiceManufacturerException(
                    message: "Failed service manufacturer error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceManufacturerException);
        }
    }

    private async ValueTask<ManufacturerValidationException> CreateAndLogValidationExceptionAsync(
        Xeption exception)
    {
        var manufacturerValidationException = new ManufacturerValidationException(
            message: "Manufacturer validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(manufacturerValidationException);

        return manufacturerValidationException;
    }

    private async ValueTask<ManufacturerDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
        Xeption exception)
    {
        var manufacturerDependencyException = new ManufacturerDependencyException(
            message: "Manufacturer dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogCriticalAsync(manufacturerDependencyException);

        return manufacturerDependencyException;
    }

    private async ValueTask<ManufacturerDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
        Xeption exception)
    {
        var manufacturerDependencyValidationException = new ManufacturerDependencyValidationException(
            message: "Manufacturer dependency validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(manufacturerDependencyValidationException);

        return manufacturerDependencyValidationException;
    }

    private async ValueTask<ManufacturerDependencyException> CreateAndLogDependencyExceptionAsync(
        Xeption exception)
    {
        var manufacturerDependencyException = new ManufacturerDependencyException(
            message: "Manufacturer dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(manufacturerDependencyException);

        return manufacturerDependencyException;
    }

    private async ValueTask<ManufacturerServiceException> CreateAndLogServiceExceptionAsync(
       Xeption exception)
    {
        var manufacturerServiceException = new ManufacturerServiceException(
            message: "Service error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(manufacturerServiceException);

        return manufacturerServiceException;
    }
}