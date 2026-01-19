// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using EFxceptions.Models.Exceptions;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.ExclusionsPerCustomers;
using RctDataFeed10.Api.Models.Foundations.ExclusionsPerCustomers.Exceptions;

using Xeptions;

namespace RctDataFeed10.Api.Services.Foundations.ExclusionsPerCustomers;

public partial class ExclusionsPerCustomerService
{
    private delegate ValueTask<ExclusionsPerCustomer> ReturningExclusionsPerCustomerFunction();
    private delegate ValueTask<IQueryable<ExclusionsPerCustomer>> ReturningExclusionsPerCustomersFunction();

    private async ValueTask<ExclusionsPerCustomer> TryCatch(ReturningExclusionsPerCustomerFunction returningExclusionsPerCustomerFunction)
    {
        try
        {
            await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();
            return await returningExclusionsPerCustomerFunction();
        }
        catch (NullExclusionsPerCustomerException nullExclusionsPerCustomerException)
        {
            throw await CreateAndLogValidationExceptionAsync(nullExclusionsPerCustomerException);
        }
        catch (InvalidExclusionsPerCustomerException invalidExclusionsPerCustomerException)
        {
            throw await CreateAndLogValidationExceptionAsync(invalidExclusionsPerCustomerException);
        }
        catch (NotFoundExclusionsPerCustomerException notFoundExclusionsPerCustomerException)
        {
            throw await CreateAndLogValidationExceptionAsync(notFoundExclusionsPerCustomerException);
        }
        catch (SqlException sqlException)
        {
            var failedStorageExclusionsPerCustomerException = new FailedStorageExclusionsPerCustomerException(
                message: "Failed ExclusionsPerCustomer storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageExclusionsPerCustomerException);
        }
        catch (DuplicateKeyException duplicateKeyException)
        {
            var alreadyExistsExclusionsPerCustomerException =
                new AlreadyExistsExclusionsPerCustomerException(
                    message: "ExclusionsPerCustomer already exists error occurred.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            throw await CreateAndLogDependencyValidationExceptionAsync(alreadyExistsExclusionsPerCustomerException);
        }
        catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
        {
            var concurrencyGemException =
                new LockedExclusionsPerCustomerException(
                    message: "Locked ExclusionsPerCustomer record error occurred, please try again.",
                    innerException: dbUpdateConcurrencyException);

            throw await CreateAndLogDependencyValidationExceptionAsync(concurrencyGemException);
        }
        catch (DbUpdateException dbUpdateException)
        {
            var failedOperationExclusionsPerCustomerException =
                new FailedOperationExclusionsPerCustomerException(
                    message: "Failed operation ExclusionsPerCustomer  error occurred, contact support.",
                    innerException: dbUpdateException);

            throw await CreateAndLogDependencyExceptionAsync(failedOperationExclusionsPerCustomerException);
        }
        catch (Exception exception)
        {
            var failedServiceExclusionsPerCustomerException =
                new FailedServiceExclusionsPerCustomerException(
                    message: "Failed service ExclusionsPerCustomer error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceExclusionsPerCustomerException);
        }
    }

    private async ValueTask<IQueryable<ExclusionsPerCustomer>> TryCatch(ReturningExclusionsPerCustomersFunction returningExclusionsPerCustomersFunction)
    {
        try
        {
            return await returningExclusionsPerCustomersFunction();
        }
        catch (SqlException sqlException)
        {
            var failedStorageExclusionsPerCustomerException = new FailedStorageExclusionsPerCustomerException(
                message: "Failed ExclusionsPerCustomer storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageExclusionsPerCustomerException);
        }
        catch (Exception exception)
        {
            var failedServiceExclusionsPerCustomerException =
                new FailedServiceExclusionsPerCustomerException(
                    message: "Failed service ExclusionsPerCustomer error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceExclusionsPerCustomerException);
        }
    }

    private async ValueTask<ExclusionsPerCustomerValidationException> CreateAndLogValidationExceptionAsync(
        Xeption exception)
    {
        var ExclusionsPerCustomerValidationException = new ExclusionsPerCustomerValidationException(
            message: "ExclusionsPerCustomer validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(ExclusionsPerCustomerValidationException);

        return ExclusionsPerCustomerValidationException;
    }

    private async ValueTask<ExclusionsPerCustomerDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
        Xeption exception)
    {
        var ExclusionsPerCustomerDependencyException = new ExclusionsPerCustomerDependencyException(
            message: "ExclusionsPerCustomer dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogCriticalAsync(ExclusionsPerCustomerDependencyException);

        return ExclusionsPerCustomerDependencyException;
    }

    private async ValueTask<ExclusionsPerCustomerDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
        Xeption exception)
    {
        var ExclusionsPerCustomerDependencyValidationException = new ExclusionsPerCustomerDependencyValidationException(
            message: "ExclusionsPerCustomer dependency validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(ExclusionsPerCustomerDependencyValidationException);

        return ExclusionsPerCustomerDependencyValidationException;
    }

    private async ValueTask<ExclusionsPerCustomerDependencyException> CreateAndLogDependencyExceptionAsync(
        Xeption exception)
    {
        var ExclusionsPerCustomerDependencyException = new ExclusionsPerCustomerDependencyException(
            message: "ExclusionsPerCustomer dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(ExclusionsPerCustomerDependencyException);

        return ExclusionsPerCustomerDependencyException;
    }

    private async ValueTask<ExclusionsPerCustomerServiceException> CreateAndLogServiceExceptionAsync(
       Xeption exception)
    {
        var ExclusionsPerCustomerServiceException = new ExclusionsPerCustomerServiceException(
            message: "Service error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(ExclusionsPerCustomerServiceException);

        return ExclusionsPerCustomerServiceException;
    }
}