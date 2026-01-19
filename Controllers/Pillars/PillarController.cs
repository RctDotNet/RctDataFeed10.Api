// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Mvc;

using RctDataFeed10.Api.Models.Foundations.Pillars;
using RctDataFeed10.Api.Models.Foundations.Pillars.Exceptions;
using RctDataFeed10.Api.Services.Foundations.Pillars;

using RESTFulSense.Controllers;

namespace RctDataFeed10.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class PillarsController : RESTFulController
{
    private readonly IPillarService PillarService;

    public PillarsController(IPillarService PillarService) =>
        this.PillarService = PillarService;

    [HttpPost]
    public async ValueTask<ActionResult<Pillar>> PostPillarAsync(Pillar pillar)
    {
        try
        {
            Pillar addedPillar =
                await this.PillarService.AddPillarAsync(pillar);

            return Created(addedPillar);
        }
        catch (PillarValidationException pillarValidationException)
        {
            return BadRequest(pillarValidationException.InnerException);
        }
        catch (PillarDependencyValidationException pillarDependencyValidationException)
            when (pillarDependencyValidationException.InnerException is AlreadyExistsPillarException)
        {
            return Conflict(pillarDependencyValidationException.InnerException);
        }
        catch (PillarDependencyValidationException pillarDependencyValidationException)
        {
            return BadRequest(pillarDependencyValidationException.InnerException);
        }
        catch (PillarDependencyException pillarValidationException)
        {
            return InternalServerError(pillarValidationException);
        }
        catch (PillarServiceException pillarServiceException)
        {
            return InternalServerError(pillarServiceException);
        }
    }


    [HttpGet]
    public async ValueTask<ActionResult<IQueryable<Pillar>>> GetAllPillars()
    {
        try
        {
            IQueryable<Pillar> retrievedPillars =
                await this.PillarService.RetrieveAllPillarsAsync();

            return Ok(retrievedPillars);
        }
        catch (PillarDependencyException PillarDependencyException)
        {
            return InternalServerError(PillarDependencyException);
        }
        catch (PillarServiceException PillarServiceException)
        {
            return InternalServerError(PillarServiceException);
        }
    }

    [HttpGet("{id}")]
    public async ValueTask<ActionResult<Pillar>> GetPillarByIdAsync(Guid id)
    {
        try
        {
            Pillar Pillar = await this.PillarService.RetrievePillarByIdAsync(id);

            return Ok(Pillar);
        }
        catch (PillarValidationException PillarValidationException)
            when (PillarValidationException.InnerException is NotFoundPillarException)
        {
            return NotFound(PillarValidationException.InnerException);
        }
        catch (PillarValidationException PillarValidationException)
        {
            return BadRequest(PillarValidationException.InnerException);
        }
        catch (PillarDependencyException PillarDependencyException)
        {
            return InternalServerError(PillarDependencyException);
        }
        catch (PillarServiceException PillarServiceException)
        {
            return InternalServerError(PillarServiceException);
        }
    }

    [HttpPut]
    public async ValueTask<ActionResult<Pillar>> PutPillarAsync(Pillar pillar)
    {
        try
        {
            Pillar modifiedPillar =
                await this.PillarService.ModifyPillarAsync(pillar);

            return Ok(modifiedPillar);
        }
        catch (PillarValidationException PillarValidationException)
            when (PillarValidationException.InnerException is NotFoundPillarException)
        {
            return NotFound(PillarValidationException.InnerException);
        }
        catch (PillarValidationException PillarValidationException)
        {
            return BadRequest(PillarValidationException.InnerException);
        }
        catch (PillarDependencyValidationException PillarDependencyValidationException)
           when (PillarDependencyValidationException.InnerException is AlreadyExistsPillarException)
        {
            return Conflict(PillarDependencyValidationException.InnerException);
        }
        catch (PillarDependencyException PillarDependencyException)
        {
            return InternalServerError(PillarDependencyException);
        }
        catch (PillarServiceException PillarServiceException)
        {
            return InternalServerError(PillarServiceException);
        }
    }

    [HttpDelete("{id}")]
    public async ValueTask<ActionResult<Pillar>> DeletePillarByIdAsync(Guid id)
    {
        try
        {
            Pillar deletedPillar =
                await this.PillarService.RemovePillarByIdAsync(id);

            return Ok(deletedPillar);
        }
        catch (PillarValidationException PillarValidationException)
            when (PillarValidationException.InnerException is NotFoundPillarException)
        {
            return NotFound(PillarValidationException.InnerException);
        }
        catch (PillarValidationException PillarValidationException)
        {
            return BadRequest(PillarValidationException.InnerException);
        }
        catch (PillarDependencyValidationException PillarDependencyValidationException)
            when (PillarDependencyValidationException.InnerException is LockedPillarException)
        {
            return Locked(PillarDependencyValidationException.InnerException);
        }
        catch (PillarDependencyValidationException PillarDependencyValidationException)
        {
            return BadRequest(PillarDependencyValidationException);
        }
        catch (PillarDependencyException PillarDependencyException)
        {
            return InternalServerError(PillarDependencyException);
        }
        catch (PillarServiceException PillarServiceException)
        {
            return InternalServerError(PillarServiceException);
        }
    }
}
