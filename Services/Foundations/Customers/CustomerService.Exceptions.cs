// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using EFxceptions.Models.Exceptions;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.Customers;
using RctDataFeed10.Api.Models.Foundations.Customers.Exceptions;

using Xeptions;

namespace RctDataFeed10.Api.Services.Foundations.Customers;

public partial class CustomerService
{
    private delegate ValueTask<Customer> ReturningCustomerFunction();
    private delegate ValueTask<IQueryable<Customer>> ReturningCustomersFunction();
    private delegate ValueTask<List<Customer>> ReturningCustomersListFunction();

    private async ValueTask<Customer> TryCatch(ReturningCustomerFunction returningCustomerFunction)
    {
        try
        {
            await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();
            return await returningCustomerFunction();
        }
        catch (NullCustomerException nullCustomerException)
        {
            throw await CreateAndLogValidationExceptionAsync(nullCustomerException);
        }
        catch (InvalidCustomerException invalidCustomerException)
        {
            throw await CreateAndLogValidationExceptionAsync(invalidCustomerException);
        }
        catch (NotFoundCustomerException notFoundCustomerException)
        {
            throw await CreateAndLogValidationExceptionAsync(notFoundCustomerException);
        }
        catch (SqlException sqlException)
        {
            var failedStorageCustomerException = new FailedStorageCustomerException(
                message: "Failed customer storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageCustomerException);
        }
        catch (DuplicateKeyException duplicateKeyException)
        {
            var alreadyExistsCustomerException =
                new AlreadyExistsCustomerException(
                    message: "Customer already exists error occurred.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            throw await CreateAndLogDependencyValidationExceptionAsync(alreadyExistsCustomerException);
        }
        catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
        {
            var concurrencyGemException =
                new LockedCustomerException(
                    message: "Locked customer record error occurred, please try again.",
                    innerException: dbUpdateConcurrencyException);

            throw await CreateAndLogDependencyValidationExceptionAsync(concurrencyGemException);
        }
        catch (DbUpdateException dbUpdateException)
        {
            var failedOperationCustomerException =
                new FailedOperationCustomerException(
                    message: "Failed operation customer  error occurred, contact support.",
                    innerException: dbUpdateException);

            throw await CreateAndLogDependencyExceptionAsync(failedOperationCustomerException);
        }
        catch (Exception exception)
        {
            var failedServiceCustomerException =
                new FailedServiceCustomerException(
                    message: "Failed service customer error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceCustomerException);
        }
    }

    private async ValueTask<IQueryable<Customer>> TryCatch(ReturningCustomersFunction returningCustomersFunction)
    {
        try
        {
            return await returningCustomersFunction();
        }
        catch (SqlException sqlException)
        {
            var failedStorageCustomerException = new FailedStorageCustomerException(
                message: "Failed customer storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageCustomerException);
        }
        catch (Exception exception)
        {
            var failedServiceCustomerException =
                new FailedServiceCustomerException(
                    message: "Failed service customer error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceCustomerException);
        }
    }

    private async ValueTask<List<Customer>> TryCatch(ReturningCustomersListFunction returningCustomersListFunction)
    {
        try
        {
            return await returningCustomersListFunction();
        }
        catch (SqlException sqlException)
        {
            var failedStorageCustomerException = new FailedStorageCustomerException(
                message: "Failed customer storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageCustomerException);
        }
        catch (Exception exception)
        {
            var failedServiceCustomerException =
                new FailedServiceCustomerException(
                    message: "Failed service customer error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceCustomerException);
        }
    }

    private async ValueTask<CustomerValidationException> CreateAndLogValidationExceptionAsync(
        Xeption exception)
    {
        var customerValidationException = new CustomerValidationException(
            message: "Customer validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(customerValidationException);

        return customerValidationException;
    }

    private async ValueTask<CustomerDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
        Xeption exception)
    {
        var customerDependencyException = new CustomerDependencyException(
            message: "Customer dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogCriticalAsync(customerDependencyException);

        return customerDependencyException;
    }

    private async ValueTask<CustomerDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
        Xeption exception)
    {
        var customerDependencyValidationException = new CustomerDependencyValidationException(
            message: "Customer dependency validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(customerDependencyValidationException);

        return customerDependencyValidationException;
    }

    private async ValueTask<CustomerDependencyException> CreateAndLogDependencyExceptionAsync(
        Xeption exception)
    {
        var customerDependencyException = new CustomerDependencyException(
            message: "Customer dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(customerDependencyException);

        return customerDependencyException;
    }

    private async ValueTask<CustomerServiceException> CreateAndLogServiceExceptionAsync(
       Xeption exception)
    {
        var customerServiceException = new CustomerServiceException(
            message: "Service error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(customerServiceException);

        return customerServiceException;
    }
}