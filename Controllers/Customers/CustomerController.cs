// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Mvc;

using RctDataFeed10.Api.Models.Foundations.Customers;
using RctDataFeed10.Api.Models.Foundations.Customers.Exceptions;
using RctDataFeed10.Api.Services.Foundations.Customers;

using RESTFulSense.Controllers;

namespace RctDataFeed10.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class CustomersController : RESTFulController
{
    private readonly ICustomerService CustomerService;

    public CustomersController(ICustomerService CustomerService) =>
        this.CustomerService = CustomerService;

    [HttpPost]
    public async ValueTask<ActionResult<Customer>> PostCustomerAsync(Customer customer)
    {
        try
        {
            Customer addedCustomer =
                await this.CustomerService.AddCustomerAsync(customer);

            return Created(addedCustomer);
        }
        catch (CustomerValidationException customerValidationException)
        {
            return BadRequest(customerValidationException.InnerException);
        }
        catch (CustomerDependencyValidationException customerDependencyValidationException)
            when (customerDependencyValidationException.InnerException is AlreadyExistsCustomerException)
        {
            return Conflict(customerDependencyValidationException.InnerException);
        }
        catch (CustomerDependencyValidationException customerDependencyValidationException)
        {
            return BadRequest(customerDependencyValidationException.InnerException);
        }
        catch (CustomerDependencyException customerValidationException)
        {
            return InternalServerError(customerValidationException);
        }
        catch (CustomerServiceException customerServiceException)
        {
            return InternalServerError(customerServiceException);
        }
    }


    [HttpGet]
    public async ValueTask<ActionResult<IQueryable<Customer>>> GetAllCustomers()
    {
        try
        {
            IQueryable<Customer> retrievedCustomers =
                await this.CustomerService.RetrieveAllCustomersAsync();

            return Ok(retrievedCustomers);
        }
        catch (CustomerDependencyException CustomerDependencyException)
        {
            return InternalServerError(CustomerDependencyException);
        }
        catch (CustomerServiceException CustomerServiceException)
        {
            return InternalServerError(CustomerServiceException);
        }
    }

    [HttpGet("{id}")]
    public async ValueTask<ActionResult<Customer>> GetCustomerByIdAsync(Guid id)
    {
        try
        {
            Customer Customer = await this.CustomerService.RetrieveCustomerByIdAsync(id);

            return Ok(Customer);
        }
        catch (CustomerValidationException CustomerValidationException)
            when (CustomerValidationException.InnerException is NotFoundCustomerException)
        {
            return NotFound(CustomerValidationException.InnerException);
        }
        catch (CustomerValidationException CustomerValidationException)
        {
            return BadRequest(CustomerValidationException.InnerException);
        }
        catch (CustomerDependencyException CustomerDependencyException)
        {
            return InternalServerError(CustomerDependencyException);
        }
        catch (CustomerServiceException CustomerServiceException)
        {
            return InternalServerError(CustomerServiceException);
        }
    }

    [HttpPut]
    public async ValueTask<ActionResult<Customer>> PutCustomerAsync(Customer customer)
    {
        try
        {
            Customer modifiedCustomer =
                await this.CustomerService.ModifyCustomerAsync(customer);

            return Ok(modifiedCustomer);
        }
        catch (CustomerValidationException CustomerValidationException)
            when (CustomerValidationException.InnerException is NotFoundCustomerException)
        {
            return NotFound(CustomerValidationException.InnerException);
        }
        catch (CustomerValidationException CustomerValidationException)
        {
            return BadRequest(CustomerValidationException.InnerException);
        }
        catch (CustomerDependencyValidationException CustomerDependencyValidationException)
           when (CustomerDependencyValidationException.InnerException is AlreadyExistsCustomerException)
        {
            return Conflict(CustomerDependencyValidationException.InnerException);
        }
        catch (CustomerDependencyException CustomerDependencyException)
        {
            return InternalServerError(CustomerDependencyException);
        }
        catch (CustomerServiceException CustomerServiceException)
        {
            return InternalServerError(CustomerServiceException);
        }
    }

    [HttpDelete("{id}")]
    public async ValueTask<ActionResult<Customer>> DeleteCustomerByIdAsync(Guid id)
    {
        try
        {
            Customer deletedCustomer =
                await this.CustomerService.RemoveCustomerByIdAsync(id);

            return Ok(deletedCustomer);
        }
        catch (CustomerValidationException CustomerValidationException)
            when (CustomerValidationException.InnerException is NotFoundCustomerException)
        {
            return NotFound(CustomerValidationException.InnerException);
        }
        catch (CustomerValidationException CustomerValidationException)
        {
            return BadRequest(CustomerValidationException.InnerException);
        }
        catch (CustomerDependencyValidationException CustomerDependencyValidationException)
            when (CustomerDependencyValidationException.InnerException is LockedCustomerException)
        {
            return Locked(CustomerDependencyValidationException.InnerException);
        }
        catch (CustomerDependencyValidationException CustomerDependencyValidationException)
        {
            return BadRequest(CustomerDependencyValidationException);
        }
        catch (CustomerDependencyException CustomerDependencyException)
        {
            return InternalServerError(CustomerDependencyException);
        }
        catch (CustomerServiceException CustomerServiceException)
        {
            return InternalServerError(CustomerServiceException);
        }
    }
}
