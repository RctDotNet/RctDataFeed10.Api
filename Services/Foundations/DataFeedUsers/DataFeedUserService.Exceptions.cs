// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using EFxceptions.Models.Exceptions;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.DataFeedUsers;
using RctDataFeed10.Api.Models.Foundations.DataFeedUsers.Exceptions;

using Xeptions;

namespace RctDataFeed10.Api.Services.Foundations.DataFeedUsers;

public partial class DataFeedUserService
{
    private delegate ValueTask<DataFeedUser> ReturningDataFeedUserFunction();
    private delegate ValueTask<IQueryable<DataFeedUser>> ReturningDataFeedUsersFunction();

    private async ValueTask<DataFeedUser> TryCatch(ReturningDataFeedUserFunction returningDataFeedUserFunction)
    {
        try
        {
            await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();
            return await returningDataFeedUserFunction();
        }
        catch (NullDataFeedUserException nullDataFeedUserException)
        {
            throw await CreateAndLogValidationExceptionAsync(nullDataFeedUserException);
        }
        catch (InvalidDataFeedUserException invalidDataFeedUserException)
        {
            throw await CreateAndLogValidationExceptionAsync(invalidDataFeedUserException);
        }
        catch (NotFoundDataFeedUserException notFoundDataFeedUserException)
        {
            throw await CreateAndLogValidationExceptionAsync(notFoundDataFeedUserException);
        }
        catch (SqlException sqlException)
        {
            var failedStorageDataFeedUserException = new FailedStorageDataFeedUserException(
                message: "Failed DataFeedUser storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageDataFeedUserException);
        }
        catch (DuplicateKeyException duplicateKeyException)
        {
            var alreadyExistsDataFeedUserException =
                new AlreadyExistsDataFeedUserException(
                    message: "DataFeedUser already exists error occurred.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            throw await CreateAndLogDependencyValidationExceptionAsync(alreadyExistsDataFeedUserException);
        }
        catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
        {
            var concurrencyGemException =
                new LockedDataFeedUserException(
                    message: "Locked DataFeedUser record error occurred, please try again.",
                    innerException: dbUpdateConcurrencyException);

            throw await CreateAndLogDependencyValidationExceptionAsync(concurrencyGemException);
        }
        catch (DbUpdateException dbUpdateException)
        {
            var failedOperationDataFeedUserException =
                new FailedOperationDataFeedUserException(
                    message: "Failed operation DataFeedUser  error occurred, contact support.",
                    innerException: dbUpdateException);

            throw await CreateAndLogDependencyExceptionAsync(failedOperationDataFeedUserException);
        }
        catch (Exception exception)
        {
            var failedServiceDataFeedUserException =
                new FailedServiceDataFeedUserException(
                    message: "Failed service DataFeedUser error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceDataFeedUserException);
        }
    }

    private async ValueTask<IQueryable<DataFeedUser>> TryCatch(ReturningDataFeedUsersFunction returningDataFeedUsersFunction)
    {
        try
        {
            return await returningDataFeedUsersFunction();
        }
        catch (SqlException sqlException)
        {
            var failedStorageDataFeedUserException = new FailedStorageDataFeedUserException(
                message: "Failed DataFeedUser storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageDataFeedUserException);
        }
        catch (Exception exception)
        {
            var failedServiceDataFeedUserException =
                new FailedServiceDataFeedUserException(
                    message: "Failed service DataFeedUser error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceDataFeedUserException);
        }
    }

    private async ValueTask<DataFeedUserValidationException> CreateAndLogValidationExceptionAsync(
        Xeption exception)
    {
        var DataFeedUserValidationException = new DataFeedUserValidationException(
            message: "DataFeedUser validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(DataFeedUserValidationException);

        return DataFeedUserValidationException;
    }

    private async ValueTask<DataFeedUserDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
        Xeption exception)
    {
        var DataFeedUserDependencyException = new DataFeedUserDependencyException(
            message: "DataFeedUser dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogCriticalAsync(DataFeedUserDependencyException);

        return DataFeedUserDependencyException;
    }

    private async ValueTask<DataFeedUserDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
        Xeption exception)
    {
        var DataFeedUserDependencyValidationException = new DataFeedUserDependencyValidationException(
            message: "DataFeedUser dependency validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(DataFeedUserDependencyValidationException);

        return DataFeedUserDependencyValidationException;
    }

    private async ValueTask<DataFeedUserDependencyException> CreateAndLogDependencyExceptionAsync(
        Xeption exception)
    {
        var DataFeedUserDependencyException = new DataFeedUserDependencyException(
            message: "DataFeedUser dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(DataFeedUserDependencyException);

        return DataFeedUserDependencyException;
    }

    private async ValueTask<DataFeedUserServiceException> CreateAndLogServiceExceptionAsync(
       Xeption exception)
    {
        var DataFeedUserServiceException = new DataFeedUserServiceException(
            message: "Service error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(DataFeedUserServiceException);

        return DataFeedUserServiceException;
    }
}