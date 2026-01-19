// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Mvc;

using RctDataFeed10.Api.Models.Foundations.WarpSubClasses;
using RctDataFeed10.Api.Models.Foundations.WarpSubClasses.Exceptions;
using RctDataFeed10.Api.Services.Foundations.WarpSubClasses;

using RESTFulSense.Controllers;

namespace RctDataFeed10.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class WarpSubClassesController : RESTFulController
{
    private readonly IWarpSubClassService WarpSubClassService;

    public WarpSubClassesController(IWarpSubClassService WarpSubClassService) =>
        this.WarpSubClassService = WarpSubClassService;

    [HttpPost]
    public async ValueTask<ActionResult<WarpSubClass>> PostWarpSubClassAsync(WarpSubClass warpSubClass)
    {
        try
        {
            WarpSubClass addedWarpSubClass =
                await this.WarpSubClassService.AddWarpSubClassAsync(warpSubClass);

            return Created(addedWarpSubClass);
        }
        catch (WarpSubClassValidationException warpSubClassValidationException)
        {
            return BadRequest(warpSubClassValidationException.InnerException);
        }
        catch (WarpSubClassDependencyValidationException warpSubClassDependencyValidationException)
            when (warpSubClassDependencyValidationException.InnerException is AlreadyExistsWarpSubClassException)
        {
            return Conflict(warpSubClassDependencyValidationException.InnerException);
        }
        catch (WarpSubClassDependencyValidationException warpSubClassDependencyValidationException)
        {
            return BadRequest(warpSubClassDependencyValidationException.InnerException);
        }
        catch (WarpSubClassDependencyException warpSubClassValidationException)
        {
            return InternalServerError(warpSubClassValidationException);
        }
        catch (WarpSubClassServiceException warpSubClassServiceException)
        {
            return InternalServerError(warpSubClassServiceException);
        }
    }


    [HttpGet]
    public async ValueTask<ActionResult<IQueryable<WarpSubClass>>> GetAllWarpSubClasses()
    {
        try
        {
            IQueryable<WarpSubClass> retrievedWarpSubClasses =
                await this.WarpSubClassService.RetrieveAllWarpSubClassesAsync();

            return Ok(retrievedWarpSubClasses);
        }
        catch (WarpSubClassDependencyException WarpSubClassDependencyException)
        {
            return InternalServerError(WarpSubClassDependencyException);
        }
        catch (WarpSubClassServiceException WarpSubClassServiceException)
        {
            return InternalServerError(WarpSubClassServiceException);
        }
    }

    [HttpGet("{id}")]
    public async ValueTask<ActionResult<WarpSubClass>> GetWarpSubClassByIdAsync(Guid id)
    {
        try
        {
            WarpSubClass WarpSubClass = await this.WarpSubClassService.RetrieveWarpSubClassByIdAsync(id);

            return Ok(WarpSubClass);
        }
        catch (WarpSubClassValidationException WarpSubClassValidationException)
            when (WarpSubClassValidationException.InnerException is NotFoundWarpSubClassException)
        {
            return NotFound(WarpSubClassValidationException.InnerException);
        }
        catch (WarpSubClassValidationException WarpSubClassValidationException)
        {
            return BadRequest(WarpSubClassValidationException.InnerException);
        }
        catch (WarpSubClassDependencyException WarpSubClassDependencyException)
        {
            return InternalServerError(WarpSubClassDependencyException);
        }
        catch (WarpSubClassServiceException WarpSubClassServiceException)
        {
            return InternalServerError(WarpSubClassServiceException);
        }
    }

    [HttpPut]
    public async ValueTask<ActionResult<WarpSubClass>> PutWarpSubClassAsync(WarpSubClass warpSubClass)
    {
        try
        {
            WarpSubClass modifiedWarpSubClass =
                await this.WarpSubClassService.ModifyWarpSubClassAsync(warpSubClass);

            return Ok(modifiedWarpSubClass);
        }
        catch (WarpSubClassValidationException WarpSubClassValidationException)
            when (WarpSubClassValidationException.InnerException is NotFoundWarpSubClassException)
        {
            return NotFound(WarpSubClassValidationException.InnerException);
        }
        catch (WarpSubClassValidationException WarpSubClassValidationException)
        {
            return BadRequest(WarpSubClassValidationException.InnerException);
        }
        catch (WarpSubClassDependencyValidationException WarpSubClassDependencyValidationException)
           when (WarpSubClassDependencyValidationException.InnerException is AlreadyExistsWarpSubClassException)
        {
            return Conflict(WarpSubClassDependencyValidationException.InnerException);
        }
        catch (WarpSubClassDependencyException WarpSubClassDependencyException)
        {
            return InternalServerError(WarpSubClassDependencyException);
        }
        catch (WarpSubClassServiceException WarpSubClassServiceException)
        {
            return InternalServerError(WarpSubClassServiceException);
        }
    }

    [HttpDelete("{id}")]
    public async ValueTask<ActionResult<WarpSubClass>> DeleteWarpSubClassByIdAsync(Guid id)
    {
        try
        {
            WarpSubClass deletedWarpSubClass =
                await this.WarpSubClassService.RemoveWarpSubClassByIdAsync(id);

            return Ok(deletedWarpSubClass);
        }
        catch (WarpSubClassValidationException WarpSubClassValidationException)
            when (WarpSubClassValidationException.InnerException is NotFoundWarpSubClassException)
        {
            return NotFound(WarpSubClassValidationException.InnerException);
        }
        catch (WarpSubClassValidationException WarpSubClassValidationException)
        {
            return BadRequest(WarpSubClassValidationException.InnerException);
        }
        catch (WarpSubClassDependencyValidationException WarpSubClassDependencyValidationException)
            when (WarpSubClassDependencyValidationException.InnerException is LockedWarpSubClassException)
        {
            return Locked(WarpSubClassDependencyValidationException.InnerException);
        }
        catch (WarpSubClassDependencyValidationException WarpSubClassDependencyValidationException)
        {
            return BadRequest(WarpSubClassDependencyValidationException);
        }
        catch (WarpSubClassDependencyException WarpSubClassDependencyException)
        {
            return InternalServerError(WarpSubClassDependencyException);
        }
        catch (WarpSubClassServiceException WarpSubClassServiceException)
        {
            return InternalServerError(WarpSubClassServiceException);
        }
    }
}
