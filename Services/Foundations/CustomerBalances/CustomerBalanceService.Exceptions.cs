// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using EFxceptions.Models.Exceptions;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.CustomerBalances;
using RctDataFeed10.Api.Models.Foundations.CustomerBalances.Exceptions;

using Xeptions;

namespace RctDataFeed10.Api.Services.Foundations.CustomerBalances;

public partial class CustomerBalanceService
{
    private delegate ValueTask<CustomerBalance> ReturningCustomerBalanceFunction();
    private delegate ValueTask<IQueryable<CustomerBalance>> ReturningCustomerBalancesFunction();

    private async ValueTask<CustomerBalance> TryCatch(ReturningCustomerBalanceFunction returningCustomerBalanceFunction)
    {
        try
        {
            await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();
            return await returningCustomerBalanceFunction();
        }
        catch (NullCustomerBalanceException nullCustomerBalanceException)
        {
            throw await CreateAndLogValidationExceptionAsync(nullCustomerBalanceException);
        }
        catch (InvalidCustomerBalanceException invalidCustomerBalanceException)
        {
            throw await CreateAndLogValidationExceptionAsync(invalidCustomerBalanceException);
        }
        catch (NotFoundCustomerBalanceException notFoundCustomerBalanceException)
        {
            throw await CreateAndLogValidationExceptionAsync(notFoundCustomerBalanceException);
        }
        catch (SqlException sqlException)
        {
            var failedStorageCustomerBalanceException = new FailedStorageCustomerBalanceException(
                message: "Failed customerBalance storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageCustomerBalanceException);
        }
        catch (DuplicateKeyException duplicateKeyException)
        {
            var alreadyExistsCustomerBalanceException =
                new AlreadyExistsCustomerBalanceException(
                    message: "CustomerBalance already exists error occurred.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            throw await CreateAndLogDependencyValidationExceptionAsync(alreadyExistsCustomerBalanceException);
        }
        catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
        {
            var concurrencyGemException =
                new LockedCustomerBalanceException(
                    message: "Locked customerBalance record error occurred, please try again.",
                    innerException: dbUpdateConcurrencyException);

            throw await CreateAndLogDependencyValidationExceptionAsync(concurrencyGemException);
        }
        catch (DbUpdateException dbUpdateException)
        {
            var failedOperationCustomerBalanceException =
                new FailedOperationCustomerBalanceException(
                    message: "Failed operation customerBalance  error occurred, contact support.",
                    innerException: dbUpdateException);

            throw await CreateAndLogDependencyExceptionAsync(failedOperationCustomerBalanceException);
        }
        catch (Exception exception)
        {
            var failedServiceCustomerBalanceException =
                new FailedServiceCustomerBalanceException(
                    message: "Failed service customerBalance error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceCustomerBalanceException);
        }
    }

    private async ValueTask<IQueryable<CustomerBalance>> TryCatch(ReturningCustomerBalancesFunction returningCustomerBalancesFunction)
    {
        try
        {
            return await returningCustomerBalancesFunction();
        }
        catch (SqlException sqlException)
        {
            var failedStorageCustomerBalanceException = new FailedStorageCustomerBalanceException(
                message: "Failed customerBalance storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageCustomerBalanceException);
        }
        catch (Exception exception)
        {
            var failedServiceCustomerBalanceException =
                new FailedServiceCustomerBalanceException(
                    message: "Failed service customerBalance error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceCustomerBalanceException);
        }
    }

    private async ValueTask<CustomerBalanceValidationException> CreateAndLogValidationExceptionAsync(
        Xeption exception)
    {
        var customerBalanceValidationException = new CustomerBalanceValidationException(
            message: "CustomerBalance validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(customerBalanceValidationException);

        return customerBalanceValidationException;
    }

    private async ValueTask<CustomerBalanceDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
        Xeption exception)
    {
        var customerBalanceDependencyException = new CustomerBalanceDependencyException(
            message: "CustomerBalance dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogCriticalAsync(customerBalanceDependencyException);

        return customerBalanceDependencyException;
    }

    private async ValueTask<CustomerBalanceDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
        Xeption exception)
    {
        var customerBalanceDependencyValidationException = new CustomerBalanceDependencyValidationException(
            message: "CustomerBalance dependency validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(customerBalanceDependencyValidationException);

        return customerBalanceDependencyValidationException;
    }

    private async ValueTask<CustomerBalanceDependencyException> CreateAndLogDependencyExceptionAsync(
        Xeption exception)
    {
        var customerBalanceDependencyException = new CustomerBalanceDependencyException(
            message: "CustomerBalance dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(customerBalanceDependencyException);

        return customerBalanceDependencyException;
    }

    private async ValueTask<CustomerBalanceServiceException> CreateAndLogServiceExceptionAsync(
       Xeption exception)
    {
        var customerBalanceServiceException = new CustomerBalanceServiceException(
            message: "Service error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(customerBalanceServiceException);

        return customerBalanceServiceException;
    }
}