// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Mvc;

using RctDataFeed10.Api.Models.Foundations.WarpCategories;
using RctDataFeed10.Api.Models.Foundations.WarpCategories.Exceptions;
using RctDataFeed10.Api.Services.Foundations.WarpCategories;

using RESTFulSense.Controllers;

namespace RctDataFeed10.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class WarpCategoriesController : RESTFulController
{
    private readonly IWarpCategoryService WarpCategoryService;

    public WarpCategoriesController(IWarpCategoryService WarpCategoryService) =>
        this.WarpCategoryService = WarpCategoryService;

    [HttpPost]
    public async ValueTask<ActionResult<WarpCategory>> PostWarpCategoryAsync(WarpCategory warpCategory)
    {
        try
        {
            WarpCategory addedWarpCategory =
                await this.WarpCategoryService.AddWarpCategoryAsync(warpCategory);

            return Created(addedWarpCategory);
        }
        catch (WarpCategoryValidationException warpCategoryValidationException)
        {
            return BadRequest(warpCategoryValidationException.InnerException);
        }
        catch (WarpCategoryDependencyValidationException warpCategoryDependencyValidationException)
            when (warpCategoryDependencyValidationException.InnerException is AlreadyExistsWarpCategoryException)
        {
            return Conflict(warpCategoryDependencyValidationException.InnerException);
        }
        catch (WarpCategoryDependencyValidationException warpCategoryDependencyValidationException)
        {
            return BadRequest(warpCategoryDependencyValidationException.InnerException);
        }
        catch (WarpCategoryDependencyException warpCategoryValidationException)
        {
            return InternalServerError(warpCategoryValidationException);
        }
        catch (WarpCategoryServiceException warpCategoryServiceException)
        {
            return InternalServerError(warpCategoryServiceException);
        }
    }


    [HttpGet]
    public async ValueTask<ActionResult<IQueryable<WarpCategory>>> GetAllWarpCategories()
    {
        try
        {
            IQueryable<WarpCategory> retrievedWarpCategories =
                await this.WarpCategoryService.RetrieveAllWarpCategoriesAsync();

            return Ok(retrievedWarpCategories);
        }
        catch (WarpCategoryDependencyException WarpCategoryDependencyException)
        {
            return InternalServerError(WarpCategoryDependencyException);
        }
        catch (WarpCategoryServiceException WarpCategoryServiceException)
        {
            return InternalServerError(WarpCategoryServiceException);
        }
    }

    [HttpGet("{id}")]
    public async ValueTask<ActionResult<WarpCategory>> GetWarpCategoryByIdAsync(Guid id)
    {
        try
        {
            WarpCategory WarpCategory = await this.WarpCategoryService.RetrieveWarpCategoryByIdAsync(id);

            return Ok(WarpCategory);
        }
        catch (WarpCategoryValidationException WarpCategoryValidationException)
            when (WarpCategoryValidationException.InnerException is NotFoundWarpCategoryException)
        {
            return NotFound(WarpCategoryValidationException.InnerException);
        }
        catch (WarpCategoryValidationException WarpCategoryValidationException)
        {
            return BadRequest(WarpCategoryValidationException.InnerException);
        }
        catch (WarpCategoryDependencyException WarpCategoryDependencyException)
        {
            return InternalServerError(WarpCategoryDependencyException);
        }
        catch (WarpCategoryServiceException WarpCategoryServiceException)
        {
            return InternalServerError(WarpCategoryServiceException);
        }
    }

    [HttpPut]
    public async ValueTask<ActionResult<WarpCategory>> PutWarpCategoryAsync(WarpCategory warpCategory)
    {
        try
        {
            WarpCategory modifiedWarpCategory =
                await this.WarpCategoryService.ModifyWarpCategoryAsync(warpCategory);

            return Ok(modifiedWarpCategory);
        }
        catch (WarpCategoryValidationException WarpCategoryValidationException)
            when (WarpCategoryValidationException.InnerException is NotFoundWarpCategoryException)
        {
            return NotFound(WarpCategoryValidationException.InnerException);
        }
        catch (WarpCategoryValidationException WarpCategoryValidationException)
        {
            return BadRequest(WarpCategoryValidationException.InnerException);
        }
        catch (WarpCategoryDependencyValidationException WarpCategoryDependencyValidationException)
           when (WarpCategoryDependencyValidationException.InnerException is AlreadyExistsWarpCategoryException)
        {
            return Conflict(WarpCategoryDependencyValidationException.InnerException);
        }
        catch (WarpCategoryDependencyException WarpCategoryDependencyException)
        {
            return InternalServerError(WarpCategoryDependencyException);
        }
        catch (WarpCategoryServiceException WarpCategoryServiceException)
        {
            return InternalServerError(WarpCategoryServiceException);
        }
    }

    [HttpDelete("{id}")]
    public async ValueTask<ActionResult<WarpCategory>> DeleteWarpCategoryByIdAsync(Guid id)
    {
        try
        {
            WarpCategory deletedWarpCategory =
                await this.WarpCategoryService.RemoveWarpCategoryByIdAsync(id);

            return Ok(deletedWarpCategory);
        }
        catch (WarpCategoryValidationException WarpCategoryValidationException)
            when (WarpCategoryValidationException.InnerException is NotFoundWarpCategoryException)
        {
            return NotFound(WarpCategoryValidationException.InnerException);
        }
        catch (WarpCategoryValidationException WarpCategoryValidationException)
        {
            return BadRequest(WarpCategoryValidationException.InnerException);
        }
        catch (WarpCategoryDependencyValidationException WarpCategoryDependencyValidationException)
            when (WarpCategoryDependencyValidationException.InnerException is LockedWarpCategoryException)
        {
            return Locked(WarpCategoryDependencyValidationException.InnerException);
        }
        catch (WarpCategoryDependencyValidationException WarpCategoryDependencyValidationException)
        {
            return BadRequest(WarpCategoryDependencyValidationException);
        }
        catch (WarpCategoryDependencyException WarpCategoryDependencyException)
        {
            return InternalServerError(WarpCategoryDependencyException);
        }
        catch (WarpCategoryServiceException WarpCategoryServiceException)
        {
            return InternalServerError(WarpCategoryServiceException);
        }
    }
}
