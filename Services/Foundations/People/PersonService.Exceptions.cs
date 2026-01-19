// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using EFxceptions.Models.Exceptions;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.People;
using RctDataFeed10.Api.Models.Foundations.People.Exceptions;

using Xeptions;

namespace RctDataFeed10.Api.Services.Foundations.People;

public partial class PersonService
{
    private delegate ValueTask<Person> ReturningPersonFunction();
    private delegate ValueTask<IQueryable<Person>> ReturningPeopleFunction();

    private async ValueTask<Person> TryCatch(ReturningPersonFunction returningPersonFunction)
    {
        try
        {
            await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();
            return await returningPersonFunction();
        }
        catch (NullPersonException nullPersonException)
        {
            throw await CreateAndLogValidationExceptionAsync(nullPersonException);
        }
        catch (InvalidPersonException invalidPersonException)
        {
            throw await CreateAndLogValidationExceptionAsync(invalidPersonException);
        }
        catch (NotFoundPersonException notFoundPersonException)
        {
            throw await CreateAndLogValidationExceptionAsync(notFoundPersonException);
        }
        catch (SqlException sqlException)
        {
            var failedStoragePersonException = new FailedStoragePersonException(
                message: "Failed person storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStoragePersonException);
        }
        catch (DuplicateKeyException duplicateKeyException)
        {
            var alreadyExistsPersonException =
                new AlreadyExistsPersonException(
                    message: "Person already exists error occurred.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            throw await CreateAndLogDependencyValidationExceptionAsync(alreadyExistsPersonException);
        }
        catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
        {
            var concurrencyGemException =
                new LockedPersonException(
                    message: "Locked person record error occurred, please try again.",
                    innerException: dbUpdateConcurrencyException);

            throw await CreateAndLogDependencyValidationExceptionAsync(concurrencyGemException);
        }
        catch (DbUpdateException dbUpdateException)
        {
            var failedOperationPersonException =
                new FailedOperationPersonException(
                    message: "Failed operation person  error occurred, contact support.",
                    innerException: dbUpdateException);

            throw await CreateAndLogDependencyExceptionAsync(failedOperationPersonException);
        }
        catch (Exception exception)
        {
            var failedServicePersonException =
                new FailedServicePersonException(
                    message: "Failed service person error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServicePersonException);
        }
    }

    private async ValueTask<IQueryable<Person>> TryCatch(ReturningPeopleFunction returningPeopleFunction)
    {
        try
        {
            return await returningPeopleFunction();
        }
        catch (SqlException sqlException)
        {
            var failedStoragePersonException = new FailedStoragePersonException(
                message: "Failed person storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStoragePersonException);
        }
        catch (Exception exception)
        {
            var failedServicePersonException =
                new FailedServicePersonException(
                    message: "Failed service person error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServicePersonException);
        }
    }

    private async ValueTask<PersonValidationException> CreateAndLogValidationExceptionAsync(
        Xeption exception)
    {
        var personValidationException = new PersonValidationException(
            message: "Person validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(personValidationException);

        return personValidationException;
    }

    private async ValueTask<PersonDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
        Xeption exception)
    {
        var personDependencyException = new PersonDependencyException(
            message: "Person dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogCriticalAsync(personDependencyException);

        return personDependencyException;
    }

    private async ValueTask<PersonDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
        Xeption exception)
    {
        var personDependencyValidationException = new PersonDependencyValidationException(
            message: "Person dependency validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(personDependencyValidationException);

        return personDependencyValidationException;
    }

    private async ValueTask<PersonDependencyException> CreateAndLogDependencyExceptionAsync(
        Xeption exception)
    {
        var personDependencyException = new PersonDependencyException(
            message: "Person dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(personDependencyException);

        return personDependencyException;
    }

    private async ValueTask<PersonServiceException> CreateAndLogServiceExceptionAsync(
       Xeption exception)
    {
        var personServiceException = new PersonServiceException(
            message: "Service error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(personServiceException);

        return personServiceException;
    }
}