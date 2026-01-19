// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Mvc;

using RctDataFeed10.Api.Models.Foundations.SubCategories;
using RctDataFeed10.Api.Models.Foundations.SubCategories.Exceptions;
using RctDataFeed10.Api.Services.Foundations.SubCategories;

using RESTFulSense.Controllers;

namespace RctDataFeed10.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class SubCategoriesController : RESTFulController
{
    private readonly ISubCategoryService SubCategoryService;

    public SubCategoriesController(ISubCategoryService SubCategoryService) =>
        this.SubCategoryService = SubCategoryService;

    [HttpPost]
    public async ValueTask<ActionResult<SubCategory>> PostSubCategoryAsync(SubCategory subCategory)
    {
        try
        {
            SubCategory addedSubCategory =
                await this.SubCategoryService.AddSubCategoryAsync(subCategory);

            return Created(addedSubCategory);
        }
        catch (SubCategoryValidationException subCategoryValidationException)
        {
            return BadRequest(subCategoryValidationException.InnerException);
        }
        catch (SubCategoryDependencyValidationException subCategoryDependencyValidationException)
            when (subCategoryDependencyValidationException.InnerException is AlreadyExistsSubCategoryException)
        {
            return Conflict(subCategoryDependencyValidationException.InnerException);
        }
        catch (SubCategoryDependencyValidationException subCategoryDependencyValidationException)
        {
            return BadRequest(subCategoryDependencyValidationException.InnerException);
        }
        catch (SubCategoryDependencyException subCategoryValidationException)
        {
            return InternalServerError(subCategoryValidationException);
        }
        catch (SubCategoryServiceException subCategoryServiceException)
        {
            return InternalServerError(subCategoryServiceException);
        }
    }


    [HttpGet]
    public async ValueTask<ActionResult<IQueryable<SubCategory>>> GetAllSubCategories()
    {
        try
        {
            IQueryable<SubCategory> retrievedSubCategories =
                await this.SubCategoryService.RetrieveAllSubCategoriesAsync();

            return Ok(retrievedSubCategories);
        }
        catch (SubCategoryDependencyException SubCategoryDependencyException)
        {
            return InternalServerError(SubCategoryDependencyException);
        }
        catch (SubCategoryServiceException SubCategoryServiceException)
        {
            return InternalServerError(SubCategoryServiceException);
        }
    }

    [HttpGet("{id}")]
    public async ValueTask<ActionResult<SubCategory>> GetSubCategoryByIdAsync(Guid id)
    {
        try
        {
            SubCategory SubCategory = await this.SubCategoryService.RetrieveSubCategoryByIdAsync(id);

            return Ok(SubCategory);
        }
        catch (SubCategoryValidationException SubCategoryValidationException)
            when (SubCategoryValidationException.InnerException is NotFoundSubCategoryException)
        {
            return NotFound(SubCategoryValidationException.InnerException);
        }
        catch (SubCategoryValidationException SubCategoryValidationException)
        {
            return BadRequest(SubCategoryValidationException.InnerException);
        }
        catch (SubCategoryDependencyException SubCategoryDependencyException)
        {
            return InternalServerError(SubCategoryDependencyException);
        }
        catch (SubCategoryServiceException SubCategoryServiceException)
        {
            return InternalServerError(SubCategoryServiceException);
        }
    }

    [HttpPut]
    public async ValueTask<ActionResult<SubCategory>> PutSubCategoryAsync(SubCategory subCategory)
    {
        try
        {
            SubCategory modifiedSubCategory =
                await this.SubCategoryService.ModifySubCategoryAsync(subCategory);

            return Ok(modifiedSubCategory);
        }
        catch (SubCategoryValidationException SubCategoryValidationException)
            when (SubCategoryValidationException.InnerException is NotFoundSubCategoryException)
        {
            return NotFound(SubCategoryValidationException.InnerException);
        }
        catch (SubCategoryValidationException SubCategoryValidationException)
        {
            return BadRequest(SubCategoryValidationException.InnerException);
        }
        catch (SubCategoryDependencyValidationException SubCategoryDependencyValidationException)
           when (SubCategoryDependencyValidationException.InnerException is AlreadyExistsSubCategoryException)
        {
            return Conflict(SubCategoryDependencyValidationException.InnerException);
        }
        catch (SubCategoryDependencyException SubCategoryDependencyException)
        {
            return InternalServerError(SubCategoryDependencyException);
        }
        catch (SubCategoryServiceException SubCategoryServiceException)
        {
            return InternalServerError(SubCategoryServiceException);
        }
    }

    [HttpDelete("{id}")]
    public async ValueTask<ActionResult<SubCategory>> DeleteSubCategoryByIdAsync(Guid id)
    {
        try
        {
            SubCategory deletedSubCategory =
                await this.SubCategoryService.RemoveSubCategoryByIdAsync(id);

            return Ok(deletedSubCategory);
        }
        catch (SubCategoryValidationException SubCategoryValidationException)
            when (SubCategoryValidationException.InnerException is NotFoundSubCategoryException)
        {
            return NotFound(SubCategoryValidationException.InnerException);
        }
        catch (SubCategoryValidationException SubCategoryValidationException)
        {
            return BadRequest(SubCategoryValidationException.InnerException);
        }
        catch (SubCategoryDependencyValidationException SubCategoryDependencyValidationException)
            when (SubCategoryDependencyValidationException.InnerException is LockedSubCategoryException)
        {
            return Locked(SubCategoryDependencyValidationException.InnerException);
        }
        catch (SubCategoryDependencyValidationException SubCategoryDependencyValidationException)
        {
            return BadRequest(SubCategoryDependencyValidationException);
        }
        catch (SubCategoryDependencyException SubCategoryDependencyException)
        {
            return InternalServerError(SubCategoryDependencyException);
        }
        catch (SubCategoryServiceException SubCategoryServiceException)
        {
            return InternalServerError(SubCategoryServiceException);
        }
    }
}
