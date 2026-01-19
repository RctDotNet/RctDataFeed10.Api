// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Mvc;

using RctDataFeed10.Api.Models.Foundations.ExclusionsPerCustomers;
using RctDataFeed10.Api.Models.Foundations.ExclusionsPerCustomers.Exceptions;
using RctDataFeed10.Api.Services.Foundations.ExclusionsPerCustomers;

using RESTFulSense.Controllers;

namespace RctDataFeed10.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExclusionsPerCustomersController : RESTFulController
{
    private readonly IExclusionsPerCustomerService ExclusionsPerCustomerService;

    public ExclusionsPerCustomersController(IExclusionsPerCustomerService ExclusionsPerCustomerService) =>
        this.ExclusionsPerCustomerService = ExclusionsPerCustomerService;

    [HttpPost]
    public async ValueTask<ActionResult<ExclusionsPerCustomer>> PostExclusionsPerCustomerAsync(ExclusionsPerCustomer ExclusionsPerCustomer)
    {
        try
        {
            ExclusionsPerCustomer addedExclusionsPerCustomer =
                await this.ExclusionsPerCustomerService.AddExclusionsPerCustomerAsync(ExclusionsPerCustomer);

            return Created(addedExclusionsPerCustomer);
        }
        catch (ExclusionsPerCustomerValidationException ExclusionsPerCustomerValidationException)
        {
            return BadRequest(ExclusionsPerCustomerValidationException.InnerException);
        }
        catch (ExclusionsPerCustomerDependencyValidationException ExclusionsPerCustomerDependencyValidationException)
            when (ExclusionsPerCustomerDependencyValidationException.InnerException is AlreadyExistsExclusionsPerCustomerException)
        {
            return Conflict(ExclusionsPerCustomerDependencyValidationException.InnerException);
        }
        catch (ExclusionsPerCustomerDependencyValidationException ExclusionsPerCustomerDependencyValidationException)
        {
            return BadRequest(ExclusionsPerCustomerDependencyValidationException.InnerException);
        }
        catch (ExclusionsPerCustomerDependencyException ExclusionsPerCustomerValidationException)
        {
            return InternalServerError(ExclusionsPerCustomerValidationException);
        }
        catch (ExclusionsPerCustomerServiceException ExclusionsPerCustomerServiceException)
        {
            return InternalServerError(ExclusionsPerCustomerServiceException);
        }
    }


    [HttpGet]
    public async ValueTask<ActionResult<IQueryable<ExclusionsPerCustomer>>> GetAllExclusionsPerCustomers()
    {
        try
        {
            IQueryable<ExclusionsPerCustomer> retrievedExclusionsPerCustomers =
                await this.ExclusionsPerCustomerService.RetrieveAllExclusionsPerCustomersAsync();

            return Ok(retrievedExclusionsPerCustomers);
        }
        catch (ExclusionsPerCustomerDependencyException ExclusionsPerCustomerDependencyException)
        {
            return InternalServerError(ExclusionsPerCustomerDependencyException);
        }
        catch (ExclusionsPerCustomerServiceException ExclusionsPerCustomerServiceException)
        {
            return InternalServerError(ExclusionsPerCustomerServiceException);
        }
    }

    [HttpGet("{id}")]
    public async ValueTask<ActionResult<ExclusionsPerCustomer>> GetExclusionsPerCustomerByIdAsync(int id)
    {
        try
        {
            ExclusionsPerCustomer ExclusionsPerCustomer = await this.ExclusionsPerCustomerService.RetrieveExclusionsPerCustomerByIdAsync(id);

            return Ok(ExclusionsPerCustomer);
        }
        catch (ExclusionsPerCustomerValidationException ExclusionsPerCustomerValidationException)
            when (ExclusionsPerCustomerValidationException.InnerException is NotFoundExclusionsPerCustomerException)
        {
            return NotFound(ExclusionsPerCustomerValidationException.InnerException);
        }
        catch (ExclusionsPerCustomerValidationException ExclusionsPerCustomerValidationException)
        {
            return BadRequest(ExclusionsPerCustomerValidationException.InnerException);
        }
        catch (ExclusionsPerCustomerDependencyException ExclusionsPerCustomerDependencyException)
        {
            return InternalServerError(ExclusionsPerCustomerDependencyException);
        }
        catch (ExclusionsPerCustomerServiceException ExclusionsPerCustomerServiceException)
        {
            return InternalServerError(ExclusionsPerCustomerServiceException);
        }
    }

    [HttpPut]
    public async ValueTask<ActionResult<ExclusionsPerCustomer>> PutExclusionsPerCustomerAsync(ExclusionsPerCustomer ExclusionsPerCustomer)
    {
        try
        {
            ExclusionsPerCustomer modifiedExclusionsPerCustomer =
                await this.ExclusionsPerCustomerService.ModifyExclusionsPerCustomerAsync(ExclusionsPerCustomer);

            return Ok(modifiedExclusionsPerCustomer);
        }
        catch (ExclusionsPerCustomerValidationException ExclusionsPerCustomerValidationException)
            when (ExclusionsPerCustomerValidationException.InnerException is NotFoundExclusionsPerCustomerException)
        {
            return NotFound(ExclusionsPerCustomerValidationException.InnerException);
        }
        catch (ExclusionsPerCustomerValidationException ExclusionsPerCustomerValidationException)
        {
            return BadRequest(ExclusionsPerCustomerValidationException.InnerException);
        }
        catch (ExclusionsPerCustomerDependencyValidationException ExclusionsPerCustomerDependencyValidationException)
           when (ExclusionsPerCustomerDependencyValidationException.InnerException is AlreadyExistsExclusionsPerCustomerException)
        {
            return Conflict(ExclusionsPerCustomerDependencyValidationException.InnerException);
        }
        catch (ExclusionsPerCustomerDependencyException ExclusionsPerCustomerDependencyException)
        {
            return InternalServerError(ExclusionsPerCustomerDependencyException);
        }
        catch (ExclusionsPerCustomerServiceException ExclusionsPerCustomerServiceException)
        {
            return InternalServerError(ExclusionsPerCustomerServiceException);
        }
    }

    [HttpDelete("{id}")]
    public async ValueTask<ActionResult<ExclusionsPerCustomer>> DeleteExclusionsPerCustomerByIdAsync(int id)
    {
        try
        {
            ExclusionsPerCustomer deletedExclusionsPerCustomer =
                await this.ExclusionsPerCustomerService.RemoveExclusionsPerCustomerByIdAsync(id);

            return Ok(deletedExclusionsPerCustomer);
        }
        catch (ExclusionsPerCustomerValidationException ExclusionsPerCustomerValidationException)
            when (ExclusionsPerCustomerValidationException.InnerException is NotFoundExclusionsPerCustomerException)
        {
            return NotFound(ExclusionsPerCustomerValidationException.InnerException);
        }
        catch (ExclusionsPerCustomerValidationException ExclusionsPerCustomerValidationException)
        {
            return BadRequest(ExclusionsPerCustomerValidationException.InnerException);
        }
        catch (ExclusionsPerCustomerDependencyValidationException ExclusionsPerCustomerDependencyValidationException)
            when (ExclusionsPerCustomerDependencyValidationException.InnerException is LockedExclusionsPerCustomerException)
        {
            return Locked(ExclusionsPerCustomerDependencyValidationException.InnerException);
        }
        catch (ExclusionsPerCustomerDependencyValidationException ExclusionsPerCustomerDependencyValidationException)
        {
            return BadRequest(ExclusionsPerCustomerDependencyValidationException);
        }
        catch (ExclusionsPerCustomerDependencyException ExclusionsPerCustomerDependencyException)
        {
            return InternalServerError(ExclusionsPerCustomerDependencyException);
        }
        catch (ExclusionsPerCustomerServiceException ExclusionsPerCustomerServiceException)
        {
            return InternalServerError(ExclusionsPerCustomerServiceException);
        }
    }
}
