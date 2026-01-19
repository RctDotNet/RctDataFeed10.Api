// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using EFxceptions.Models.Exceptions;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.RegisteredUsers;
using RctDataFeed10.Api.Models.Foundations.RegisteredUsers.Exceptions;

using Xeptions;

namespace RctDataFeed10.Api.Services.Foundations.RegisteredUsers;

public partial class RegisteredUserService
{
    private delegate ValueTask<RegisteredUser> ReturningRegisteredUserFunction();
    private delegate ValueTask<IQueryable<RegisteredUser>> ReturningRegisteredUsersFunction();

    private async ValueTask<RegisteredUser> TryCatch(ReturningRegisteredUserFunction returningRegisteredUserFunction)
    {
        try
        {
            await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();
            return await returningRegisteredUserFunction();
        }
        catch (NullRegisteredUserException nullRegisteredUserException)
        {
            throw await CreateAndLogValidationExceptionAsync(nullRegisteredUserException);
        }
        catch (InvalidRegisteredUserException invalidRegisteredUserException)
        {
            throw await CreateAndLogValidationExceptionAsync(invalidRegisteredUserException);
        }
        catch (NotFoundRegisteredUserException notFoundRegisteredUserException)
        {
            throw await CreateAndLogValidationExceptionAsync(notFoundRegisteredUserException);
        }
        catch (SqlException sqlException)
        {
            var failedStorageRegisteredUserException = new FailedStorageRegisteredUserException(
                message: "Failed registeredUser storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageRegisteredUserException);
        }
        catch (DuplicateKeyException duplicateKeyException)
        {
            var alreadyExistsRegisteredUserException =
                new AlreadyExistsRegisteredUserException(
                    message: "RegisteredUser already exists error occurred.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            throw await CreateAndLogDependencyValidationExceptionAsync(alreadyExistsRegisteredUserException);
        }
        catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
        {
            var concurrencyGemException =
                new LockedRegisteredUserException(
                    message: "Locked registeredUser record error occurred, please try again.",
                    innerException: dbUpdateConcurrencyException);

            throw await CreateAndLogDependencyValidationExceptionAsync(concurrencyGemException);
        }
        catch (DbUpdateException dbUpdateException)
        {
            var failedOperationRegisteredUserException =
                new FailedOperationRegisteredUserException(
                    message: "Failed operation registeredUser  error occurred, contact support.",
                    innerException: dbUpdateException);

            throw await CreateAndLogDependencyExceptionAsync(failedOperationRegisteredUserException);
        }
        catch (Exception exception)
        {
            var failedServiceRegisteredUserException =
                new FailedServiceRegisteredUserException(
                    message: "Failed service registeredUser error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceRegisteredUserException);
        }
    }

    private async ValueTask<IQueryable<RegisteredUser>> TryCatch(ReturningRegisteredUsersFunction returningRegisteredUsersFunction)
    {
        try
        {
            return await returningRegisteredUsersFunction();
        }
        catch (SqlException sqlException)
        {
            var failedStorageRegisteredUserException = new FailedStorageRegisteredUserException(
                message: "Failed registeredUser storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageRegisteredUserException);
        }
        catch (Exception exception)
        {
            var failedServiceRegisteredUserException =
                new FailedServiceRegisteredUserException(
                    message: "Failed service registeredUser error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceRegisteredUserException);
        }
    }

    private async ValueTask<RegisteredUserValidationException> CreateAndLogValidationExceptionAsync(
        Xeption exception)
    {
        var registeredUserValidationException = new RegisteredUserValidationException(
            message: "RegisteredUser validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(registeredUserValidationException);

        return registeredUserValidationException;
    }

    private async ValueTask<RegisteredUserDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
        Xeption exception)
    {
        var registeredUserDependencyException = new RegisteredUserDependencyException(
            message: "RegisteredUser dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogCriticalAsync(registeredUserDependencyException);

        return registeredUserDependencyException;
    }

    private async ValueTask<RegisteredUserDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
        Xeption exception)
    {
        var registeredUserDependencyValidationException = new RegisteredUserDependencyValidationException(
            message: "RegisteredUser dependency validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(registeredUserDependencyValidationException);

        return registeredUserDependencyValidationException;
    }

    private async ValueTask<RegisteredUserDependencyException> CreateAndLogDependencyExceptionAsync(
        Xeption exception)
    {
        var registeredUserDependencyException = new RegisteredUserDependencyException(
            message: "RegisteredUser dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(registeredUserDependencyException);

        return registeredUserDependencyException;
    }

    private async ValueTask<RegisteredUserServiceException> CreateAndLogServiceExceptionAsync(
       Xeption exception)
    {
        var registeredUserServiceException = new RegisteredUserServiceException(
            message: "Service error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(registeredUserServiceException);

        return registeredUserServiceException;
    }
}