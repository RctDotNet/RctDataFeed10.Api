// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Mvc;

using RctDataFeed10.Api.Models.Foundations.CompanyCategories;
using RctDataFeed10.Api.Models.Foundations.CompanyCategories.Exceptions;
using RctDataFeed10.Api.Services.Foundations.CompanyCategories;

using RESTFulSense.Controllers;

namespace RctDataFeed10.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class CompanyCategoriesController : RESTFulController
{
    private readonly ICompanyCategoryService CompanyCategoryService;

    public CompanyCategoriesController(ICompanyCategoryService CompanyCategoryService) =>
        this.CompanyCategoryService = CompanyCategoryService;

    [HttpPost]
    public async ValueTask<ActionResult<CompanyCategory>> PostCompanyCategoryAsync(CompanyCategory companyCategory)
    {
        try
        {
            CompanyCategory addedCompanyCategory =
                await this.CompanyCategoryService.AddCompanyCategoryAsync(companyCategory);

            return Created(addedCompanyCategory);
        }
        catch (CompanyCategoryValidationException companyCategoryValidationException)
        {
            return BadRequest(companyCategoryValidationException.InnerException);
        }
        catch (CompanyCategoryDependencyValidationException companyCategoryDependencyValidationException)
            when (companyCategoryDependencyValidationException.InnerException is AlreadyExistsCompanyCategoryException)
        {
            return Conflict(companyCategoryDependencyValidationException.InnerException);
        }
        catch (CompanyCategoryDependencyValidationException companyCategoryDependencyValidationException)
        {
            return BadRequest(companyCategoryDependencyValidationException.InnerException);
        }
        catch (CompanyCategoryDependencyException companyCategoryValidationException)
        {
            return InternalServerError(companyCategoryValidationException);
        }
        catch (CompanyCategoryServiceException companyCategoryServiceException)
        {
            return InternalServerError(companyCategoryServiceException);
        }
    }


    [HttpGet]
    public async ValueTask<ActionResult<IQueryable<CompanyCategory>>> GetAllCompanyCategories()
    {
        try
        {
            IQueryable<CompanyCategory> retrievedCompanyCategories =
                await this.CompanyCategoryService.RetrieveAllCompanyCategoriesAsync();

            return Ok(retrievedCompanyCategories);
        }
        catch (CompanyCategoryDependencyException CompanyCategoryDependencyException)
        {
            return InternalServerError(CompanyCategoryDependencyException);
        }
        catch (CompanyCategoryServiceException CompanyCategoryServiceException)
        {
            return InternalServerError(CompanyCategoryServiceException);
        }
    }

    [HttpGet("{id}")]
    public async ValueTask<ActionResult<CompanyCategory>> GetCompanyCategoryByIdAsync(Guid id)
    {
        try
        {
            CompanyCategory CompanyCategory = await this.CompanyCategoryService.RetrieveCompanyCategoryByIdAsync(id);

            return Ok(CompanyCategory);
        }
        catch (CompanyCategoryValidationException CompanyCategoryValidationException)
            when (CompanyCategoryValidationException.InnerException is NotFoundCompanyCategoryException)
        {
            return NotFound(CompanyCategoryValidationException.InnerException);
        }
        catch (CompanyCategoryValidationException CompanyCategoryValidationException)
        {
            return BadRequest(CompanyCategoryValidationException.InnerException);
        }
        catch (CompanyCategoryDependencyException CompanyCategoryDependencyException)
        {
            return InternalServerError(CompanyCategoryDependencyException);
        }
        catch (CompanyCategoryServiceException CompanyCategoryServiceException)
        {
            return InternalServerError(CompanyCategoryServiceException);
        }
    }

    [HttpPut]
    public async ValueTask<ActionResult<CompanyCategory>> PutCompanyCategoryAsync(CompanyCategory companyCategory)
    {
        try
        {
            CompanyCategory modifiedCompanyCategory =
                await this.CompanyCategoryService.ModifyCompanyCategoryAsync(companyCategory);

            return Ok(modifiedCompanyCategory);
        }
        catch (CompanyCategoryValidationException CompanyCategoryValidationException)
            when (CompanyCategoryValidationException.InnerException is NotFoundCompanyCategoryException)
        {
            return NotFound(CompanyCategoryValidationException.InnerException);
        }
        catch (CompanyCategoryValidationException CompanyCategoryValidationException)
        {
            return BadRequest(CompanyCategoryValidationException.InnerException);
        }
        catch (CompanyCategoryDependencyValidationException CompanyCategoryDependencyValidationException)
           when (CompanyCategoryDependencyValidationException.InnerException is AlreadyExistsCompanyCategoryException)
        {
            return Conflict(CompanyCategoryDependencyValidationException.InnerException);
        }
        catch (CompanyCategoryDependencyException CompanyCategoryDependencyException)
        {
            return InternalServerError(CompanyCategoryDependencyException);
        }
        catch (CompanyCategoryServiceException CompanyCategoryServiceException)
        {
            return InternalServerError(CompanyCategoryServiceException);
        }
    }

    [HttpDelete("{id}")]
    public async ValueTask<ActionResult<CompanyCategory>> DeleteCompanyCategoryByIdAsync(Guid id)
    {
        try
        {
            CompanyCategory deletedCompanyCategory =
                await this.CompanyCategoryService.RemoveCompanyCategoryByIdAsync(id);

            return Ok(deletedCompanyCategory);
        }
        catch (CompanyCategoryValidationException CompanyCategoryValidationException)
            when (CompanyCategoryValidationException.InnerException is NotFoundCompanyCategoryException)
        {
            return NotFound(CompanyCategoryValidationException.InnerException);
        }
        catch (CompanyCategoryValidationException CompanyCategoryValidationException)
        {
            return BadRequest(CompanyCategoryValidationException.InnerException);
        }
        catch (CompanyCategoryDependencyValidationException CompanyCategoryDependencyValidationException)
            when (CompanyCategoryDependencyValidationException.InnerException is LockedCompanyCategoryException)
        {
            return Locked(CompanyCategoryDependencyValidationException.InnerException);
        }
        catch (CompanyCategoryDependencyValidationException CompanyCategoryDependencyValidationException)
        {
            return BadRequest(CompanyCategoryDependencyValidationException);
        }
        catch (CompanyCategoryDependencyException CompanyCategoryDependencyException)
        {
            return InternalServerError(CompanyCategoryDependencyException);
        }
        catch (CompanyCategoryServiceException CompanyCategoryServiceException)
        {
            return InternalServerError(CompanyCategoryServiceException);
        }
    }
}
