// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Mvc;

using RctDataFeed10.Api.Models.Foundations.CompanyTypes;
using RctDataFeed10.Api.Models.Foundations.CompanyTypes.Exceptions;
using RctDataFeed10.Api.Services.Foundations.CompanyTypes;

using RESTFulSense.Controllers;

namespace RctDataFeed10.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class CompanyTypesController : RESTFulController
{
    private readonly ICompanyTypeService CompanyTypeService;

    public CompanyTypesController(ICompanyTypeService CompanyTypeService) =>
        this.CompanyTypeService = CompanyTypeService;

    [HttpPost]
    public async ValueTask<ActionResult<CompanyType>> PostCompanyTypeAsync(CompanyType companyType)
    {
        try
        {
            CompanyType addedCompanyType =
                await this.CompanyTypeService.AddCompanyTypeAsync(companyType);

            return Created(addedCompanyType);
        }
        catch (CompanyTypeValidationException companyTypeValidationException)
        {
            return BadRequest(companyTypeValidationException.InnerException);
        }
        catch (CompanyTypeDependencyValidationException companyTypeDependencyValidationException)
            when (companyTypeDependencyValidationException.InnerException is AlreadyExistsCompanyTypeException)
        {
            return Conflict(companyTypeDependencyValidationException.InnerException);
        }
        catch (CompanyTypeDependencyValidationException companyTypeDependencyValidationException)
        {
            return BadRequest(companyTypeDependencyValidationException.InnerException);
        }
        catch (CompanyTypeDependencyException companyTypeValidationException)
        {
            return InternalServerError(companyTypeValidationException);
        }
        catch (CompanyTypeServiceException companyTypeServiceException)
        {
            return InternalServerError(companyTypeServiceException);
        }
    }


    [HttpGet]
    public async ValueTask<ActionResult<IQueryable<CompanyType>>> GetAllCompanyTypes()
    {
        try
        {
            IQueryable<CompanyType> retrievedCompanyTypes =
                await this.CompanyTypeService.RetrieveAllCompanyTypesAsync();

            return Ok(retrievedCompanyTypes);
        }
        catch (CompanyTypeDependencyException CompanyTypeDependencyException)
        {
            return InternalServerError(CompanyTypeDependencyException);
        }
        catch (CompanyTypeServiceException CompanyTypeServiceException)
        {
            return InternalServerError(CompanyTypeServiceException);
        }
    }

    [HttpGet("{id}")]
    public async ValueTask<ActionResult<CompanyType>> GetCompanyTypeByIdAsync(Guid id)
    {
        try
        {
            CompanyType CompanyType = await this.CompanyTypeService.RetrieveCompanyTypeByIdAsync(id);

            return Ok(CompanyType);
        }
        catch (CompanyTypeValidationException CompanyTypeValidationException)
            when (CompanyTypeValidationException.InnerException is NotFoundCompanyTypeException)
        {
            return NotFound(CompanyTypeValidationException.InnerException);
        }
        catch (CompanyTypeValidationException CompanyTypeValidationException)
        {
            return BadRequest(CompanyTypeValidationException.InnerException);
        }
        catch (CompanyTypeDependencyException CompanyTypeDependencyException)
        {
            return InternalServerError(CompanyTypeDependencyException);
        }
        catch (CompanyTypeServiceException CompanyTypeServiceException)
        {
            return InternalServerError(CompanyTypeServiceException);
        }
    }

    [HttpPut]
    public async ValueTask<ActionResult<CompanyType>> PutCompanyTypeAsync(CompanyType companyType)
    {
        try
        {
            CompanyType modifiedCompanyType =
                await this.CompanyTypeService.ModifyCompanyTypeAsync(companyType);

            return Ok(modifiedCompanyType);
        }
        catch (CompanyTypeValidationException CompanyTypeValidationException)
            when (CompanyTypeValidationException.InnerException is NotFoundCompanyTypeException)
        {
            return NotFound(CompanyTypeValidationException.InnerException);
        }
        catch (CompanyTypeValidationException CompanyTypeValidationException)
        {
            return BadRequest(CompanyTypeValidationException.InnerException);
        }
        catch (CompanyTypeDependencyValidationException CompanyTypeDependencyValidationException)
           when (CompanyTypeDependencyValidationException.InnerException is AlreadyExistsCompanyTypeException)
        {
            return Conflict(CompanyTypeDependencyValidationException.InnerException);
        }
        catch (CompanyTypeDependencyException CompanyTypeDependencyException)
        {
            return InternalServerError(CompanyTypeDependencyException);
        }
        catch (CompanyTypeServiceException CompanyTypeServiceException)
        {
            return InternalServerError(CompanyTypeServiceException);
        }
    }

    [HttpDelete("{id}")]
    public async ValueTask<ActionResult<CompanyType>> DeleteCompanyTypeByIdAsync(Guid id)
    {
        try
        {
            CompanyType deletedCompanyType =
                await this.CompanyTypeService.RemoveCompanyTypeByIdAsync(id);

            return Ok(deletedCompanyType);
        }
        catch (CompanyTypeValidationException CompanyTypeValidationException)
            when (CompanyTypeValidationException.InnerException is NotFoundCompanyTypeException)
        {
            return NotFound(CompanyTypeValidationException.InnerException);
        }
        catch (CompanyTypeValidationException CompanyTypeValidationException)
        {
            return BadRequest(CompanyTypeValidationException.InnerException);
        }
        catch (CompanyTypeDependencyValidationException CompanyTypeDependencyValidationException)
            when (CompanyTypeDependencyValidationException.InnerException is LockedCompanyTypeException)
        {
            return Locked(CompanyTypeDependencyValidationException.InnerException);
        }
        catch (CompanyTypeDependencyValidationException CompanyTypeDependencyValidationException)
        {
            return BadRequest(CompanyTypeDependencyValidationException);
        }
        catch (CompanyTypeDependencyException CompanyTypeDependencyException)
        {
            return InternalServerError(CompanyTypeDependencyException);
        }
        catch (CompanyTypeServiceException CompanyTypeServiceException)
        {
            return InternalServerError(CompanyTypeServiceException);
        }
    }
}
