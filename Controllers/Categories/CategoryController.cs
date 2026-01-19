// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

using RctDataFeed10.Api.Models.Foundations.Categories;
using RctDataFeed10.Api.Models.Foundations.Categories.Exceptions;
using RctDataFeed10.Api.Services.Foundations.Categories;

using RESTFulSense.Controllers;

namespace RctDataFeed10.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : RESTFulController
{
    private readonly ICategoryService CategoryService;

    public CategoriesController(ICategoryService CategoryService) =>
        this.CategoryService = CategoryService;

    [HttpPost]
    public async ValueTask<ActionResult<Category>> PostCategoryAsync(Category category)
    {
        try
        {
            Category addedCategory =
                await this.CategoryService.AddCategoryAsync(category);

            return Created(addedCategory);
        }
        catch (CategoryValidationException categoryValidationException)
        {
            return BadRequest(categoryValidationException.InnerException);
        }
        catch (CategoryDependencyValidationException categoryDependencyValidationException)
            when (categoryDependencyValidationException.InnerException is AlreadyExistsCategoryException)
        {
            return Conflict(categoryDependencyValidationException.InnerException);
        }
        catch (CategoryDependencyValidationException categoryDependencyValidationException)
        {
            return BadRequest(categoryDependencyValidationException.InnerException);
        }
        catch (CategoryDependencyException categoryValidationException)
        {
            return InternalServerError(categoryValidationException);
        }
        catch (CategoryServiceException categoryServiceException)
        {
            return InternalServerError(categoryServiceException);
        }
    }


    [HttpGet]
    [EnableQuery]
    public async ValueTask<ActionResult<IQueryable<Category>>> GetAllCategories()
    {
        try
        {
            IQueryable<Category> retrievedCategories =
                await this.CategoryService.RetrieveAllCategoriesAsync();

            return Ok(retrievedCategories);
        }
        catch (CategoryDependencyException CategoryDependencyException)
        {
            return InternalServerError(CategoryDependencyException);
        }
        catch (CategoryServiceException CategoryServiceException)
        {
            return InternalServerError(CategoryServiceException);
        }
    }

    [HttpGet("{id}")]
    public async ValueTask<ActionResult<Category>> GetCategoryByIdAsync(Guid id)
    {
        try
        {
            Category Category = await this.CategoryService.RetrieveCategoryByIdAsync(id);

            return Ok(Category);
        }
        catch (CategoryValidationException CategoryValidationException)
            when (CategoryValidationException.InnerException is NotFoundCategoryException)
        {
            return NotFound(CategoryValidationException.InnerException);
        }
        catch (CategoryValidationException CategoryValidationException)
        {
            return BadRequest(CategoryValidationException.InnerException);
        }
        catch (CategoryDependencyException CategoryDependencyException)
        {
            return InternalServerError(CategoryDependencyException);
        }
        catch (CategoryServiceException CategoryServiceException)
        {
            return InternalServerError(CategoryServiceException);
        }
    }

    [HttpPut]
    public async ValueTask<ActionResult<Category>> PutCategoryAsync(Category category)
    {
        try
        {
            Category modifiedCategory =
                await this.CategoryService.ModifyCategoryAsync(category);

            return Ok(modifiedCategory);
        }
        catch (CategoryValidationException CategoryValidationException)
            when (CategoryValidationException.InnerException is NotFoundCategoryException)
        {
            return NotFound(CategoryValidationException.InnerException);
        }
        catch (CategoryValidationException CategoryValidationException)
        {
            return BadRequest(CategoryValidationException.InnerException);
        }
        catch (CategoryDependencyValidationException CategoryDependencyValidationException)
           when (CategoryDependencyValidationException.InnerException is AlreadyExistsCategoryException)
        {
            return Conflict(CategoryDependencyValidationException.InnerException);
        }
        catch (CategoryDependencyException CategoryDependencyException)
        {
            return InternalServerError(CategoryDependencyException);
        }
        catch (CategoryServiceException CategoryServiceException)
        {
            return InternalServerError(CategoryServiceException);
        }
    }

    [HttpDelete("{id}")]
    public async ValueTask<ActionResult<Category>> DeleteCategoryByIdAsync(Guid id)
    {
        try
        {
            Category deletedCategory =
                await this.CategoryService.RemoveCategoryByIdAsync(id);

            return Ok(deletedCategory);
        }
        catch (CategoryValidationException CategoryValidationException)
            when (CategoryValidationException.InnerException is NotFoundCategoryException)
        {
            return NotFound(CategoryValidationException.InnerException);
        }
        catch (CategoryValidationException CategoryValidationException)
        {
            return BadRequest(CategoryValidationException.InnerException);
        }
        catch (CategoryDependencyValidationException CategoryDependencyValidationException)
            when (CategoryDependencyValidationException.InnerException is LockedCategoryException)
        {
            return Locked(CategoryDependencyValidationException.InnerException);
        }
        catch (CategoryDependencyValidationException CategoryDependencyValidationException)
        {
            return BadRequest(CategoryDependencyValidationException);
        }
        catch (CategoryDependencyException CategoryDependencyException)
        {
            return InternalServerError(CategoryDependencyException);
        }
        catch (CategoryServiceException CategoryServiceException)
        {
            return InternalServerError(CategoryServiceException);
        }
    }
}
