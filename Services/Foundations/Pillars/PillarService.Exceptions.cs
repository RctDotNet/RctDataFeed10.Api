// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using EFxceptions.Models.Exceptions;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.Pillars;
using RctDataFeed10.Api.Models.Foundations.Pillars.Exceptions;

using Xeptions;

namespace RctDataFeed10.Api.Services.Foundations.Pillars;

public partial class PillarService
{
    private delegate ValueTask<Pillar> ReturningPillarFunction();
    private delegate ValueTask<IQueryable<Pillar>> ReturningPillarsFunction();

    private async ValueTask<Pillar> TryCatch(ReturningPillarFunction returningPillarFunction)
    {
        try
        {
            await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();
            return await returningPillarFunction();
        }
        catch (NullPillarException nullPillarException)
        {
            throw await CreateAndLogValidationExceptionAsync(nullPillarException);
        }
        catch (InvalidPillarException invalidPillarException)
        {
            throw await CreateAndLogValidationExceptionAsync(invalidPillarException);
        }
        catch (NotFoundPillarException notFoundPillarException)
        {
            throw await CreateAndLogValidationExceptionAsync(notFoundPillarException);
        }
        catch (SqlException sqlException)
        {
            var failedStoragePillarException = new FailedStoragePillarException(
                message: "Failed pillar storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStoragePillarException);
        }
        catch (DuplicateKeyException duplicateKeyException)
        {
            var alreadyExistsPillarException =
                new AlreadyExistsPillarException(
                    message: "Pillar already exists error occurred.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            throw await CreateAndLogDependencyValidationExceptionAsync(alreadyExistsPillarException);
        }
        catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
        {
            var concurrencyGemException =
                new LockedPillarException(
                    message: "Locked pillar record error occurred, please try again.",
                    innerException: dbUpdateConcurrencyException);

            throw await CreateAndLogDependencyValidationExceptionAsync(concurrencyGemException);
        }
        catch (DbUpdateException dbUpdateException)
        {
            var failedOperationPillarException =
                new FailedOperationPillarException(
                    message: "Failed operation pillar  error occurred, contact support.",
                    innerException: dbUpdateException);

            throw await CreateAndLogDependencyExceptionAsync(failedOperationPillarException);
        }
        catch (Exception exception)
        {
            var failedServicePillarException =
                new FailedServicePillarException(
                    message: "Failed service pillar error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServicePillarException);
        }
    }

    private async ValueTask<IQueryable<Pillar>> TryCatch(ReturningPillarsFunction returningPillarsFunction)
    {
        try
        {
            return await returningPillarsFunction();
        }
        catch (SqlException sqlException)
        {
            var failedStoragePillarException = new FailedStoragePillarException(
                message: "Failed pillar storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStoragePillarException);
        }
        catch (Exception exception)
        {
            var failedServicePillarException =
                new FailedServicePillarException(
                    message: "Failed service pillar error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServicePillarException);
        }
    }

    private async ValueTask<PillarValidationException> CreateAndLogValidationExceptionAsync(
        Xeption exception)
    {
        var pillarValidationException = new PillarValidationException(
            message: "Pillar validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(pillarValidationException);

        return pillarValidationException;
    }

    private async ValueTask<PillarDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
        Xeption exception)
    {
        var pillarDependencyException = new PillarDependencyException(
            message: "Pillar dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogCriticalAsync(pillarDependencyException);

        return pillarDependencyException;
    }

    private async ValueTask<PillarDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
        Xeption exception)
    {
        var pillarDependencyValidationException = new PillarDependencyValidationException(
            message: "Pillar dependency validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(pillarDependencyValidationException);

        return pillarDependencyValidationException;
    }

    private async ValueTask<PillarDependencyException> CreateAndLogDependencyExceptionAsync(
        Xeption exception)
    {
        var pillarDependencyException = new PillarDependencyException(
            message: "Pillar dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(pillarDependencyException);

        return pillarDependencyException;
    }

    private async ValueTask<PillarServiceException> CreateAndLogServiceExceptionAsync(
       Xeption exception)
    {
        var pillarServiceException = new PillarServiceException(
            message: "Service error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(pillarServiceException);

        return pillarServiceException;
    }
}