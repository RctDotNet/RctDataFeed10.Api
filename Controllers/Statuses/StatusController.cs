// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Mvc;

using RctDataFeed10.Api.Models.Foundations.Statuses;
using RctDataFeed10.Api.Models.Foundations.Statuses.Exceptions;
using RctDataFeed10.Api.Services.Foundations.Statuses;

using RESTFulSense.Controllers;

namespace RctDataFeed10.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class StatusesController : RESTFulController
{
    private readonly IStatusService StatusService;

    public StatusesController(IStatusService StatusService) =>
        this.StatusService = StatusService;

    [HttpPost]
    public async ValueTask<ActionResult<Status>> PostStatusAsync(Status status)
    {
        try
        {
            Status addedStatus =
                await this.StatusService.AddStatusAsync(status);

            return Created(addedStatus);
        }
        catch (StatusValidationException statusValidationException)
        {
            return BadRequest(statusValidationException.InnerException);
        }
        catch (StatusDependencyValidationException statusDependencyValidationException)
            when (statusDependencyValidationException.InnerException is AlreadyExistsStatusException)
        {
            return Conflict(statusDependencyValidationException.InnerException);
        }
        catch (StatusDependencyValidationException statusDependencyValidationException)
        {
            return BadRequest(statusDependencyValidationException.InnerException);
        }
        catch (StatusDependencyException statusValidationException)
        {
            return InternalServerError(statusValidationException);
        }
        catch (StatusServiceException statusserviceException)
        {
            return InternalServerError(statusserviceException);
        }
    }


    [HttpGet]
    public async ValueTask<ActionResult<IQueryable<Status>>> GetAllStatuses()
    {
        try
        {
            IQueryable<Status> retrievedStatuses =
                await this.StatusService.RetrieveAllStatusesAsync();

            return Ok(retrievedStatuses);
        }
        catch (StatusDependencyException StatusDependencyException)
        {
            return InternalServerError(StatusDependencyException);
        }
        catch (StatusServiceException StatusServiceException)
        {
            return InternalServerError(StatusServiceException);
        }
    }

    [HttpGet("{id}")]
    public async ValueTask<ActionResult<Status>> GetStatusByIdAsync(Guid id)
    {
        try
        {
            Status Status = await this.StatusService.RetrieveStatusByIdAsync(id);

            return Ok(Status);
        }
        catch (StatusValidationException StatusValidationException)
            when (StatusValidationException.InnerException is NotFoundStatusException)
        {
            return NotFound(StatusValidationException.InnerException);
        }
        catch (StatusValidationException StatusValidationException)
        {
            return BadRequest(StatusValidationException.InnerException);
        }
        catch (StatusDependencyException StatusDependencyException)
        {
            return InternalServerError(StatusDependencyException);
        }
        catch (StatusServiceException StatusServiceException)
        {
            return InternalServerError(StatusServiceException);
        }
    }

    [HttpPut]
    public async ValueTask<ActionResult<Status>> PutStatusAsync(Status status)
    {
        try
        {
            Status modifiedStatus =
                await this.StatusService.ModifyStatusAsync(status);

            return Ok(modifiedStatus);
        }
        catch (StatusValidationException StatusValidationException)
            when (StatusValidationException.InnerException is NotFoundStatusException)
        {
            return NotFound(StatusValidationException.InnerException);
        }
        catch (StatusValidationException StatusValidationException)
        {
            return BadRequest(StatusValidationException.InnerException);
        }
        catch (StatusDependencyValidationException StatusDependencyValidationException)
           when (StatusDependencyValidationException.InnerException is AlreadyExistsStatusException)
        {
            return Conflict(StatusDependencyValidationException.InnerException);
        }
        catch (StatusDependencyException StatusDependencyException)
        {
            return InternalServerError(StatusDependencyException);
        }
        catch (StatusServiceException StatusServiceException)
        {
            return InternalServerError(StatusServiceException);
        }
    }

    [HttpDelete("{id}")]
    public async ValueTask<ActionResult<Status>> DeleteStatusByIdAsync(Guid id)
    {
        try
        {
            Status deletedStatus =
                await this.StatusService.RemoveStatusByIdAsync(id);

            return Ok(deletedStatus);
        }
        catch (StatusValidationException StatusValidationException)
            when (StatusValidationException.InnerException is NotFoundStatusException)
        {
            return NotFound(StatusValidationException.InnerException);
        }
        catch (StatusValidationException StatusValidationException)
        {
            return BadRequest(StatusValidationException.InnerException);
        }
        catch (StatusDependencyValidationException StatusDependencyValidationException)
            when (StatusDependencyValidationException.InnerException is LockedStatusException)
        {
            return Locked(StatusDependencyValidationException.InnerException);
        }
        catch (StatusDependencyValidationException StatusDependencyValidationException)
        {
            return BadRequest(StatusDependencyValidationException);
        }
        catch (StatusDependencyException StatusDependencyException)
        {
            return InternalServerError(StatusDependencyException);
        }
        catch (StatusServiceException StatusServiceException)
        {
            return InternalServerError(StatusServiceException);
        }
    }
}
