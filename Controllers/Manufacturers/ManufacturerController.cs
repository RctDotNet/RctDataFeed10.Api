// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Mvc;

using RctDataFeed10.Api.Models.Foundations.Manufacturers;
using RctDataFeed10.Api.Models.Foundations.Manufacturers.Exceptions;
using RctDataFeed10.Api.Services.Foundations.Manufacturers;

using RESTFulSense.Controllers;

namespace RctDataFeed10.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class ManufacturersController : RESTFulController
{
    private readonly IManufacturerService ManufacturerService;

    public ManufacturersController(IManufacturerService ManufacturerService) =>
        this.ManufacturerService = ManufacturerService;

    [HttpPost]
    public async ValueTask<ActionResult<Manufacturer>> PostManufacturerAsync(Manufacturer manufacturer)
    {
        try
        {
            Manufacturer addedManufacturer =
                await this.ManufacturerService.AddManufacturerAsync(manufacturer);

            return Created(addedManufacturer);
        }
        catch (ManufacturerValidationException manufacturerValidationException)
        {
            return BadRequest(manufacturerValidationException.InnerException);
        }
        catch (ManufacturerDependencyValidationException manufacturerDependencyValidationException)
            when (manufacturerDependencyValidationException.InnerException is AlreadyExistsManufacturerException)
        {
            return Conflict(manufacturerDependencyValidationException.InnerException);
        }
        catch (ManufacturerDependencyValidationException manufacturerDependencyValidationException)
        {
            return BadRequest(manufacturerDependencyValidationException.InnerException);
        }
        catch (ManufacturerDependencyException manufacturerValidationException)
        {
            return InternalServerError(manufacturerValidationException);
        }
        catch (ManufacturerServiceException manufacturerServiceException)
        {
            return InternalServerError(manufacturerServiceException);
        }
    }


    [HttpGet]
    public async ValueTask<ActionResult<IQueryable<Manufacturer>>> GetAllManufacturers()
    {
        try
        {
            IQueryable<Manufacturer> retrievedManufacturers =
                await this.ManufacturerService.RetrieveAllManufacturersAsync();

            return Ok(retrievedManufacturers);
        }
        catch (ManufacturerDependencyException ManufacturerDependencyException)
        {
            return InternalServerError(ManufacturerDependencyException);
        }
        catch (ManufacturerServiceException ManufacturerServiceException)
        {
            return InternalServerError(ManufacturerServiceException);
        }
    }

    [HttpGet("{id}")]
    public async ValueTask<ActionResult<Manufacturer>> GetManufacturerByIdAsync(Guid id)
    {
        try
        {
            Manufacturer Manufacturer = await this.ManufacturerService.RetrieveManufacturerByIdAsync(id);

            return Ok(Manufacturer);
        }
        catch (ManufacturerValidationException ManufacturerValidationException)
            when (ManufacturerValidationException.InnerException is NotFoundManufacturerException)
        {
            return NotFound(ManufacturerValidationException.InnerException);
        }
        catch (ManufacturerValidationException ManufacturerValidationException)
        {
            return BadRequest(ManufacturerValidationException.InnerException);
        }
        catch (ManufacturerDependencyException ManufacturerDependencyException)
        {
            return InternalServerError(ManufacturerDependencyException);
        }
        catch (ManufacturerServiceException ManufacturerServiceException)
        {
            return InternalServerError(ManufacturerServiceException);
        }
    }

    [HttpPut]
    public async ValueTask<ActionResult<Manufacturer>> PutManufacturerAsync(Manufacturer manufacturer)
    {
        try
        {
            Manufacturer modifiedManufacturer =
                await this.ManufacturerService.ModifyManufacturerAsync(manufacturer);

            return Ok(modifiedManufacturer);
        }
        catch (ManufacturerValidationException ManufacturerValidationException)
            when (ManufacturerValidationException.InnerException is NotFoundManufacturerException)
        {
            return NotFound(ManufacturerValidationException.InnerException);
        }
        catch (ManufacturerValidationException ManufacturerValidationException)
        {
            return BadRequest(ManufacturerValidationException.InnerException);
        }
        catch (ManufacturerDependencyValidationException ManufacturerDependencyValidationException)
           when (ManufacturerDependencyValidationException.InnerException is AlreadyExistsManufacturerException)
        {
            return Conflict(ManufacturerDependencyValidationException.InnerException);
        }
        catch (ManufacturerDependencyException ManufacturerDependencyException)
        {
            return InternalServerError(ManufacturerDependencyException);
        }
        catch (ManufacturerServiceException ManufacturerServiceException)
        {
            return InternalServerError(ManufacturerServiceException);
        }
    }

    [HttpDelete("{id}")]
    public async ValueTask<ActionResult<Manufacturer>> DeleteManufacturerByIdAsync(Guid id)
    {
        try
        {
            Manufacturer deletedManufacturer =
                await this.ManufacturerService.RemoveManufacturerByIdAsync(id);

            return Ok(deletedManufacturer);
        }
        catch (ManufacturerValidationException ManufacturerValidationException)
            when (ManufacturerValidationException.InnerException is NotFoundManufacturerException)
        {
            return NotFound(ManufacturerValidationException.InnerException);
        }
        catch (ManufacturerValidationException ManufacturerValidationException)
        {
            return BadRequest(ManufacturerValidationException.InnerException);
        }
        catch (ManufacturerDependencyValidationException ManufacturerDependencyValidationException)
            when (ManufacturerDependencyValidationException.InnerException is LockedManufacturerException)
        {
            return Locked(ManufacturerDependencyValidationException.InnerException);
        }
        catch (ManufacturerDependencyValidationException ManufacturerDependencyValidationException)
        {
            return BadRequest(ManufacturerDependencyValidationException);
        }
        catch (ManufacturerDependencyException ManufacturerDependencyException)
        {
            return InternalServerError(ManufacturerDependencyException);
        }
        catch (ManufacturerServiceException ManufacturerServiceException)
        {
            return InternalServerError(ManufacturerServiceException);
        }
    }
}
