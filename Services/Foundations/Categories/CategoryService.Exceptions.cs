// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using EFxceptions.Models.Exceptions;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.Categories;
using RctDataFeed10.Api.Models.Foundations.Categories.Exceptions;

using Xeptions;

namespace RctDataFeed10.Api.Services.Foundations.Categories;

public partial class CategoryService
{
    private delegate ValueTask<Category> ReturningCategoryFunction();
    private delegate ValueTask<IQueryable<Category>> ReturningCategoriesFunction();

    private async ValueTask<Category> TryCatch(ReturningCategoryFunction returningCategoryFunction)
    {
        try
        {
            await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();
            return await returningCategoryFunction();
        }
        catch (NullCategoryException nullCategoryException)
        {
            throw await CreateAndLogValidationExceptionAsync(nullCategoryException);
        }
        catch (InvalidCategoryException invalidCategoryException)
        {
            throw await CreateAndLogValidationExceptionAsync(invalidCategoryException);
        }
        catch (NotFoundCategoryException notFoundCategoryException)
        {
            throw await CreateAndLogValidationExceptionAsync(notFoundCategoryException);
        }
        catch (SqlException sqlException)
        {
            var failedStorageCategoryException = new FailedStorageCategoryException(
                message: "Failed category storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageCategoryException);
        }
        catch (DuplicateKeyException duplicateKeyException)
        {
            var alreadyExistsCategoryException =
                new AlreadyExistsCategoryException(
                    message: "Category already exists error occurred.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            throw await CreateAndLogDependencyValidationExceptionAsync(alreadyExistsCategoryException);
        }
        catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
        {
            var concurrencyGemException =
                new LockedCategoryException(
                    message: "Locked category record error occurred, please try again.",
                    innerException: dbUpdateConcurrencyException);

            throw await CreateAndLogDependencyValidationExceptionAsync(concurrencyGemException);
        }
        catch (DbUpdateException dbUpdateException)
        {
            var failedOperationCategoryException =
                new FailedOperationCategoryException(
                    message: "Failed operation category  error occurred, contact support.",
                    innerException: dbUpdateException);

            throw await CreateAndLogDependencyExceptionAsync(failedOperationCategoryException);
        }
        catch (Exception exception)
        {
            var failedServiceCategoryException =
                new FailedServiceCategoryException(
                    message: "Failed service category error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceCategoryException);
        }
    }

    private async ValueTask<IQueryable<Category>> TryCatch(ReturningCategoriesFunction returningCategoriesFunction)
    {
        try
        {
            return await returningCategoriesFunction();
        }
        catch (SqlException sqlException)
        {
            var failedStorageCategoryException = new FailedStorageCategoryException(
                message: "Failed category storage error occurred, contact support.",
                innerException: sqlException);

            throw await CreateAndLogCriticalDependencyExceptionAsync(failedStorageCategoryException);
        }
        catch (Exception exception)
        {
            var failedServiceCategoryException =
                new FailedServiceCategoryException(
                    message: "Failed service category error occurred, contact support.",
                    innerException: exception);

            throw await CreateAndLogServiceExceptionAsync(failedServiceCategoryException);
        }
    }

    private async ValueTask<CategoryValidationException> CreateAndLogValidationExceptionAsync(
        Xeption exception)
    {
        var categoryValidationException = new CategoryValidationException(
            message: "Category validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(categoryValidationException);

        return categoryValidationException;
    }

    private async ValueTask<CategoryDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
        Xeption exception)
    {
        var categoryDependencyException = new CategoryDependencyException(
            message: "Category dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogCriticalAsync(categoryDependencyException);

        return categoryDependencyException;
    }

    private async ValueTask<CategoryDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
        Xeption exception)
    {
        var categoryDependencyValidationException = new CategoryDependencyValidationException(
            message: "Category dependency validation error occurred, fix errors and try again.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(categoryDependencyValidationException);

        return categoryDependencyValidationException;
    }

    private async ValueTask<CategoryDependencyException> CreateAndLogDependencyExceptionAsync(
        Xeption exception)
    {
        var categoryDependencyException = new CategoryDependencyException(
            message: "Category dependency error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(categoryDependencyException);

        return categoryDependencyException;
    }

    private async ValueTask<CategoryServiceException> CreateAndLogServiceExceptionAsync(
       Xeption exception)
    {
        var categoryServiceException = new CategoryServiceException(
            message: "Service error occurred, contact support.",
            innerException: exception);

        await this.loggingBroker.LogErrorAsync(categoryServiceException);

        return categoryServiceException;
    }
}