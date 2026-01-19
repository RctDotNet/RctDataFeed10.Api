// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using EFxceptions.Models.Exceptions;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.WarpSubClasses;
using RctDataFeed10.Api.Models.Foundations.WarpSubClasses.Exceptions;

using Xeptions;

namespace RctDataFeed10.Api.Services.Foundations.WarpSubClasses;

public partial class WarpSubClassService
{
    private delegate ValueTask<WarpSubClass> ReturningWarpSubClassFunction();
    private delegate ValueTask<IQueryable<WarpSubClass>> ReturningWarpSubClassesFunction();

    private async ValueTask<WarpSubClass> TryCatch(ReturningWarpSubClassFunction returningWarpSubClassFunction)
    {
        try
        {
            await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();
            return await returningWarpSubClassFunction();
        }
        catch (NullWarpSubClassException nullWarpSubClassException)
        {
            throw await CreateAndLogValidationExceptionAsync(nullWarpSubClassException);
        }
        catch (InvalidWarpSubClassException invalidWarpSubClassException)
        {
            throw await CreateAndLogValidationExceptionAsync(invalidWarpSubClassException);
        }
        catch (NotFoundWarpSubClassException notFoundWarpSubClassException)
        {
            throw await CreateAndLogValidationExceptionAsync(notFoundWarpSubClassException);
        }
        catch (SqlException sqlException)
        {
            var failedStorageWarpSubClassException = new FailedStorageWarpSubClassException(
                message: "Failed warpSubClass storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageWarpSubClassException);
        }
        catch (DuplicateKeyException duplicateKeyException)
        {
            var alreadyExistsWarpSubClassException =
                new AlreadyExistsWarpSubClassException(
                    message: "WarpSubClass already exists error occurred.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            throw await CreateAndLogDependencyValidationExceptionAsync(alreadyExistsWarpSubClassException);
        }
        catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
        {
            var concurrencyGemException =
                new LockedWarpSubClassException(
                    message: "Locked warpSubClass record error occurred, please try again.",
                    innerException: dbUpdateConcurrencyException);

            throw await CreateAndLogDependencyValidationExceptionAsync(concurrencyGemException);
        }
        catch (DbUpdateException dbUpdateException)
        {
            var failedOperationWarpSubClassException =
                new FailedOperationWarpSubClassException(
                    message: "Failed operation warpSubClass  error occurred, contact support.",
                    innerException: dbUpdateException);

            throw await CreateAndLogDependencyExceptionAsync(failedOperationWarpSubClassException);
        }
        catch (Exception exception)
        {
            var failedServiceWarpSubClassException =
                new FailedServiceWarpSubClassException(
                    message: "Failed service warpSubClass error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceWarpSubClassException);
        }
    }

    private async ValueTask<IQueryable<WarpSubClass>> TryCatch(ReturningWarpSubClassesFunction returningWarpSubClassesFunction)
    {
        try
        {
            return await returningWarpSubClassesFunction();
        }
        catch (SqlException sqlException)
        {
            var failedStorageWarpSubClassException = new FailedStorageWarpSubClassException(
                message: "Failed warpSubClass storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageWarpSubClassException);
        }
        catch (Exception exception)
        {
            var failedServiceWarpSubClassException =
                new FailedServiceWarpSubClassException(
                    message: "Failed service warpSubClass error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceWarpSubClassException);
        }
    }

    private async ValueTask<WarpSubClassValidationException> CreateAndLogValidationExceptionAsync(
        Xeption exception)
    {
        var warpSubClassValidationException = new WarpSubClassValidationException(
            message: "WarpSubClass validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(warpSubClassValidationException);

        return warpSubClassValidationException;
    }

    private async ValueTask<WarpSubClassDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
        Xeption exception)
    {
        var warpSubClassDependencyException = new WarpSubClassDependencyException(
            message: "WarpSubClass dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogCriticalAsync(warpSubClassDependencyException);

        return warpSubClassDependencyException;
    }

    private async ValueTask<WarpSubClassDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
        Xeption exception)
    {
        var warpSubClassDependencyValidationException = new WarpSubClassDependencyValidationException(
            message: "WarpSubClass dependency validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(warpSubClassDependencyValidationException);

        return warpSubClassDependencyValidationException;
    }

    private async ValueTask<WarpSubClassDependencyException> CreateAndLogDependencyExceptionAsync(
        Xeption exception)
    {
        var warpSubClassDependencyException = new WarpSubClassDependencyException(
            message: "WarpSubClass dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(warpSubClassDependencyException);

        return warpSubClassDependencyException;
    }

    private async ValueTask<WarpSubClassServiceException> CreateAndLogServiceExceptionAsync(
       Xeption exception)
    {
        var warpSubClassServiceException = new WarpSubClassServiceException(
            message: "Service error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(warpSubClassServiceException);

        return warpSubClassServiceException;
    }
}