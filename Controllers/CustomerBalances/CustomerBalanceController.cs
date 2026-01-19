// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Mvc;

using RctDataFeed10.Api.Models.Foundations.CustomerBalances;
using RctDataFeed10.Api.Models.Foundations.CustomerBalances.Exceptions;
using RctDataFeed10.Api.Services.Foundations.CustomerBalances;

using RESTFulSense.Controllers;

namespace RctDataFeed10.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class CustomerBalancesController : RESTFulController
{
    private readonly ICustomerBalanceService CustomerBalanceService;

    public CustomerBalancesController(ICustomerBalanceService CustomerBalanceService) =>
        this.CustomerBalanceService = CustomerBalanceService;

    [HttpPost]
    public async ValueTask<ActionResult<CustomerBalance>> PostCustomerBalanceAsync(CustomerBalance customerBalance)
    {
        try
        {
            CustomerBalance addedCustomerBalance =
                await this.CustomerBalanceService.AddCustomerBalanceAsync(customerBalance);

            return Created(addedCustomerBalance);
        }
        catch (CustomerBalanceValidationException customerBalanceValidationException)
        {
            return BadRequest(customerBalanceValidationException.InnerException);
        }
        catch (CustomerBalanceDependencyValidationException customerBalanceDependencyValidationException)
            when (customerBalanceDependencyValidationException.InnerException is AlreadyExistsCustomerBalanceException)
        {
            return Conflict(customerBalanceDependencyValidationException.InnerException);
        }
        catch (CustomerBalanceDependencyValidationException customerBalanceDependencyValidationException)
        {
            return BadRequest(customerBalanceDependencyValidationException.InnerException);
        }
        catch (CustomerBalanceDependencyException customerBalanceValidationException)
        {
            return InternalServerError(customerBalanceValidationException);
        }
        catch (CustomerBalanceServiceException customerBalanceServiceException)
        {
            return InternalServerError(customerBalanceServiceException);
        }
    }


    [HttpGet]
    public async ValueTask<ActionResult<IQueryable<CustomerBalance>>> GetAllCustomerBalances()
    {
        try
        {
            IQueryable<CustomerBalance> retrievedCustomerBalances =
                await this.CustomerBalanceService.RetrieveAllCustomerBalancesAsync();

            return Ok(retrievedCustomerBalances);
        }
        catch (CustomerBalanceDependencyException CustomerBalanceDependencyException)
        {
            return InternalServerError(CustomerBalanceDependencyException);
        }
        catch (CustomerBalanceServiceException CustomerBalanceServiceException)
        {
            return InternalServerError(CustomerBalanceServiceException);
        }
    }

    [HttpGet("{id}")]
    public async ValueTask<ActionResult<CustomerBalance>> GetCustomerBalanceByIdAsync(Guid id)
    {
        try
        {
            CustomerBalance CustomerBalance = await this.CustomerBalanceService.RetrieveCustomerBalanceByIdAsync(id);

            return Ok(CustomerBalance);
        }
        catch (CustomerBalanceValidationException CustomerBalanceValidationException)
            when (CustomerBalanceValidationException.InnerException is NotFoundCustomerBalanceException)
        {
            return NotFound(CustomerBalanceValidationException.InnerException);
        }
        catch (CustomerBalanceValidationException CustomerBalanceValidationException)
        {
            return BadRequest(CustomerBalanceValidationException.InnerException);
        }
        catch (CustomerBalanceDependencyException CustomerBalanceDependencyException)
        {
            return InternalServerError(CustomerBalanceDependencyException);
        }
        catch (CustomerBalanceServiceException CustomerBalanceServiceException)
        {
            return InternalServerError(CustomerBalanceServiceException);
        }
    }

    [HttpPut]
    public async ValueTask<ActionResult<CustomerBalance>> PutCustomerBalanceAsync(CustomerBalance customerBalance)
    {
        try
        {
            CustomerBalance modifiedCustomerBalance =
                await this.CustomerBalanceService.ModifyCustomerBalanceAsync(customerBalance);

            return Ok(modifiedCustomerBalance);
        }
        catch (CustomerBalanceValidationException CustomerBalanceValidationException)
            when (CustomerBalanceValidationException.InnerException is NotFoundCustomerBalanceException)
        {
            return NotFound(CustomerBalanceValidationException.InnerException);
        }
        catch (CustomerBalanceValidationException CustomerBalanceValidationException)
        {
            return BadRequest(CustomerBalanceValidationException.InnerException);
        }
        catch (CustomerBalanceDependencyValidationException CustomerBalanceDependencyValidationException)
           when (CustomerBalanceDependencyValidationException.InnerException is AlreadyExistsCustomerBalanceException)
        {
            return Conflict(CustomerBalanceDependencyValidationException.InnerException);
        }
        catch (CustomerBalanceDependencyException CustomerBalanceDependencyException)
        {
            return InternalServerError(CustomerBalanceDependencyException);
        }
        catch (CustomerBalanceServiceException CustomerBalanceServiceException)
        {
            return InternalServerError(CustomerBalanceServiceException);
        }
    }

    [HttpDelete("{id}")]
    public async ValueTask<ActionResult<CustomerBalance>> DeleteCustomerBalanceByIdAsync(Guid id)
    {
        try
        {
            CustomerBalance deletedCustomerBalance =
                await this.CustomerBalanceService.RemoveCustomerBalanceByIdAsync(id);

            return Ok(deletedCustomerBalance);
        }
        catch (CustomerBalanceValidationException CustomerBalanceValidationException)
            when (CustomerBalanceValidationException.InnerException is NotFoundCustomerBalanceException)
        {
            return NotFound(CustomerBalanceValidationException.InnerException);
        }
        catch (CustomerBalanceValidationException CustomerBalanceValidationException)
        {
            return BadRequest(CustomerBalanceValidationException.InnerException);
        }
        catch (CustomerBalanceDependencyValidationException CustomerBalanceDependencyValidationException)
            when (CustomerBalanceDependencyValidationException.InnerException is LockedCustomerBalanceException)
        {
            return Locked(CustomerBalanceDependencyValidationException.InnerException);
        }
        catch (CustomerBalanceDependencyValidationException CustomerBalanceDependencyValidationException)
        {
            return BadRequest(CustomerBalanceDependencyValidationException);
        }
        catch (CustomerBalanceDependencyException CustomerBalanceDependencyException)
        {
            return InternalServerError(CustomerBalanceDependencyException);
        }
        catch (CustomerBalanceServiceException CustomerBalanceServiceException)
        {
            return InternalServerError(CustomerBalanceServiceException);
        }
    }
}
