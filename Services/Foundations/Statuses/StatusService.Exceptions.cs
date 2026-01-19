// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using EFxceptions.Models.Exceptions;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.Statuses;
using RctDataFeed10.Api.Models.Foundations.Statuses.Exceptions;

using Xeptions;

namespace RctDataFeed10.Api.Services.Foundations.Statuses;

public partial class StatusService
{
    private delegate ValueTask<Status> ReturningStatuFunction();
    private delegate ValueTask<IQueryable<Status>> ReturningStatusesFunction();

    private async ValueTask<Status> TryCatch(ReturningStatuFunction returningStatuFunction)
    {
        try
        {
            await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();
            return await returningStatuFunction();
        }
        catch (NullStatusException nullStatusException)
        {
            throw await CreateAndLogValidationExceptionAsync(nullStatusException);
        }
        catch (InvalidStatusException invalidStatusException)
        {
            throw await CreateAndLogValidationExceptionAsync(invalidStatusException);
        }
        catch (NotFoundStatusException notFoundStatusException)
        {
            throw await CreateAndLogValidationExceptionAsync(notFoundStatusException);
        }
        catch (SqlException sqlException)
        {
            var failedStorageStatusException = new FailedStorageStatusException(
                message: "Failed status storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageStatusException);
        }
        catch (DuplicateKeyException duplicateKeyException)
        {
            var alreadyExistsStatusException =
                new AlreadyExistsStatusException(
                    message: "Status already exists error occurred.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            throw await CreateAndLogDependencyValidationExceptionAsync(alreadyExistsStatusException);
        }
        catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
        {
            var concurrencyGemException =
                new LockedStatusException(
                    message: "Locked status record error occurred, please try again.",
                    innerException: dbUpdateConcurrencyException);

            throw await CreateAndLogDependencyValidationExceptionAsync(concurrencyGemException);
        }
        catch (DbUpdateException dbUpdateException)
        {
            var failedOperationStatusException =
                new FailedOperationStatusException(
                    message: "Failed operation status  error occurred, contact support.",
                    innerException: dbUpdateException);

            throw await CreateAndLogDependencyExceptionAsync(failedOperationStatusException);
        }
        catch (Exception exception)
        {
            var failedServiceStatusException =
                new FailedServiceStatusException(
                    message: "Failed service status error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceStatusException);
        }
    }

    private async ValueTask<IQueryable<Status>> TryCatch(ReturningStatusesFunction returningStatusesFunction)
    {
        try
        {
            return await returningStatusesFunction();
        }
        catch (SqlException sqlException)
        {
            var failedStorageStatusException = new FailedStorageStatusException(
                message: "Failed status storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageStatusException);
        }
        catch (Exception exception)
        {
            var failedServiceStatusException =
                new FailedServiceStatusException(
                    message: "Failed service status error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceStatusException);
        }
    }

    private async ValueTask<StatusValidationException> CreateAndLogValidationExceptionAsync(
        Xeption exception)
    {
        var statuValidationException = new StatusValidationException(
            message: "Status validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(statuValidationException);

        return statuValidationException;
    }

    private async ValueTask<StatusDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
        Xeption exception)
    {
        var statuDependencyException = new StatusDependencyException(
            message: "Status dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogCriticalAsync(statuDependencyException);

        return statuDependencyException;
    }

    private async ValueTask<StatusDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
        Xeption exception)
    {
        var statuDependencyValidationException = new StatusDependencyValidationException(
            message: "Status dependency validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(statuDependencyValidationException);

        return statuDependencyValidationException;
    }

    private async ValueTask<StatusDependencyException> CreateAndLogDependencyExceptionAsync(
        Xeption exception)
    {
        var statuDependencyException = new StatusDependencyException(
            message: "Status dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(statuDependencyException);

        return statuDependencyException;
    }

    private async ValueTask<StatusServiceException> CreateAndLogServiceExceptionAsync(
       Xeption exception)
    {
        var statuServiceException = new StatusServiceException(
            message: "Service error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(statuServiceException);

        return statuServiceException;
    }
}