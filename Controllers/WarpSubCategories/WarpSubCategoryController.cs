// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Mvc;

using RctDataFeed10.Api.Models.Foundations.WarpSubCategories;
using RctDataFeed10.Api.Models.Foundations.WarpSubCategories.Exceptions;
using RctDataFeed10.Api.Services.Foundations.WarpSubCategories;

using RESTFulSense.Controllers;

namespace RctDataFeed10.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class WarpSubCategoriesController : RESTFulController
{
    private readonly IWarpSubCategoryService WarpSubCategoryService;

    public WarpSubCategoriesController(IWarpSubCategoryService WarpSubCategoryService) =>
        this.WarpSubCategoryService = WarpSubCategoryService;

    [HttpPost]
    public async ValueTask<ActionResult<WarpSubCategory>> PostWarpSubCategoryAsync(WarpSubCategory warpSubCategory)
    {
        try
        {
            WarpSubCategory addedWarpSubCategory =
                await this.WarpSubCategoryService.AddWarpSubCategoryAsync(warpSubCategory);

            return Created(addedWarpSubCategory);
        }
        catch (WarpSubCategoryValidationException warpSubCategoryValidationException)
        {
            return BadRequest(warpSubCategoryValidationException.InnerException);
        }
        catch (WarpSubCategoryDependencyValidationException warpSubCategoryDependencyValidationException)
            when (warpSubCategoryDependencyValidationException.InnerException is AlreadyExistsWarpSubCategoryException)
        {
            return Conflict(warpSubCategoryDependencyValidationException.InnerException);
        }
        catch (WarpSubCategoryDependencyValidationException warpSubCategoryDependencyValidationException)
        {
            return BadRequest(warpSubCategoryDependencyValidationException.InnerException);
        }
        catch (WarpSubCategoryDependencyException warpSubCategoryValidationException)
        {
            return InternalServerError(warpSubCategoryValidationException);
        }
        catch (WarpSubCategoryServiceException warpSubCategoryServiceException)
        {
            return InternalServerError(warpSubCategoryServiceException);
        }
    }


    [HttpGet]
    public async ValueTask<ActionResult<IQueryable<WarpSubCategory>>> GetAllWarpSubCategories()
    {
        try
        {
            IQueryable<WarpSubCategory> retrievedWarpSubCategories =
                await this.WarpSubCategoryService.RetrieveAllWarpSubCategoriesAsync();

            return Ok(retrievedWarpSubCategories);
        }
        catch (WarpSubCategoryDependencyException WarpSubCategoryDependencyException)
        {
            return InternalServerError(WarpSubCategoryDependencyException);
        }
        catch (WarpSubCategoryServiceException WarpSubCategoryServiceException)
        {
            return InternalServerError(WarpSubCategoryServiceException);
        }
    }

    [HttpGet("{id}")]
    public async ValueTask<ActionResult<WarpSubCategory>> GetWarpSubCategoryByIdAsync(Guid id)
    {
        try
        {
            WarpSubCategory WarpSubCategory = await this.WarpSubCategoryService.RetrieveWarpSubCategoryByIdAsync(id);

            return Ok(WarpSubCategory);
        }
        catch (WarpSubCategoryValidationException WarpSubCategoryValidationException)
            when (WarpSubCategoryValidationException.InnerException is NotFoundWarpSubCategoryException)
        {
            return NotFound(WarpSubCategoryValidationException.InnerException);
        }
        catch (WarpSubCategoryValidationException WarpSubCategoryValidationException)
        {
            return BadRequest(WarpSubCategoryValidationException.InnerException);
        }
        catch (WarpSubCategoryDependencyException WarpSubCategoryDependencyException)
        {
            return InternalServerError(WarpSubCategoryDependencyException);
        }
        catch (WarpSubCategoryServiceException WarpSubCategoryServiceException)
        {
            return InternalServerError(WarpSubCategoryServiceException);
        }
    }

    [HttpPut]
    public async ValueTask<ActionResult<WarpSubCategory>> PutWarpSubCategoryAsync(WarpSubCategory warpSubCategory)
    {
        try
        {
            WarpSubCategory modifiedWarpSubCategory =
                await this.WarpSubCategoryService.ModifyWarpSubCategoryAsync(warpSubCategory);

            return Ok(modifiedWarpSubCategory);
        }
        catch (WarpSubCategoryValidationException WarpSubCategoryValidationException)
            when (WarpSubCategoryValidationException.InnerException is NotFoundWarpSubCategoryException)
        {
            return NotFound(WarpSubCategoryValidationException.InnerException);
        }
        catch (WarpSubCategoryValidationException WarpSubCategoryValidationException)
        {
            return BadRequest(WarpSubCategoryValidationException.InnerException);
        }
        catch (WarpSubCategoryDependencyValidationException WarpSubCategoryDependencyValidationException)
           when (WarpSubCategoryDependencyValidationException.InnerException is AlreadyExistsWarpSubCategoryException)
        {
            return Conflict(WarpSubCategoryDependencyValidationException.InnerException);
        }
        catch (WarpSubCategoryDependencyException WarpSubCategoryDependencyException)
        {
            return InternalServerError(WarpSubCategoryDependencyException);
        }
        catch (WarpSubCategoryServiceException WarpSubCategoryServiceException)
        {
            return InternalServerError(WarpSubCategoryServiceException);
        }
    }

    [HttpDelete("{id}")]
    public async ValueTask<ActionResult<WarpSubCategory>> DeleteWarpSubCategoryByIdAsync(Guid id)
    {
        try
        {
            WarpSubCategory deletedWarpSubCategory =
                await this.WarpSubCategoryService.RemoveWarpSubCategoryByIdAsync(id);

            return Ok(deletedWarpSubCategory);
        }
        catch (WarpSubCategoryValidationException WarpSubCategoryValidationException)
            when (WarpSubCategoryValidationException.InnerException is NotFoundWarpSubCategoryException)
        {
            return NotFound(WarpSubCategoryValidationException.InnerException);
        }
        catch (WarpSubCategoryValidationException WarpSubCategoryValidationException)
        {
            return BadRequest(WarpSubCategoryValidationException.InnerException);
        }
        catch (WarpSubCategoryDependencyValidationException WarpSubCategoryDependencyValidationException)
            when (WarpSubCategoryDependencyValidationException.InnerException is LockedWarpSubCategoryException)
        {
            return Locked(WarpSubCategoryDependencyValidationException.InnerException);
        }
        catch (WarpSubCategoryDependencyValidationException WarpSubCategoryDependencyValidationException)
        {
            return BadRequest(WarpSubCategoryDependencyValidationException);
        }
        catch (WarpSubCategoryDependencyException WarpSubCategoryDependencyException)
        {
            return InternalServerError(WarpSubCategoryDependencyException);
        }
        catch (WarpSubCategoryServiceException WarpSubCategoryServiceException)
        {
            return InternalServerError(WarpSubCategoryServiceException);
        }
    }
}
