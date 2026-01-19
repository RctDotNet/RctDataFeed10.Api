// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Mvc;

using RctDataFeed10.Api.Models.Foundations.ProductLinesToExcludes;
using RctDataFeed10.Api.Models.Foundations.ProductLinesToExcludes.Exceptions;
using RctDataFeed10.Api.Services.Foundations.ProductLinesToExcludes;

using RESTFulSense.Controllers;

namespace RctDataFeed10.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductLinesToExcludesController : RESTFulController
{
    private readonly IProductLinesToExcludeService ProductLinesToExcludeService;

    public ProductLinesToExcludesController(IProductLinesToExcludeService ProductLinesToExcludeService) =>
        this.ProductLinesToExcludeService = ProductLinesToExcludeService;

    [HttpPost]
    public async ValueTask<ActionResult<ProductLinesToExclude>> PostProductLinesToExcludeAsync(ProductLinesToExclude ProductLinesToExclude)
    {
        try
        {
            ProductLinesToExclude addedProductLinesToExclude =
                await this.ProductLinesToExcludeService.AddProductLinesToExcludeAsync(ProductLinesToExclude);

            return Created(addedProductLinesToExclude);
        }
        catch (ProductLinesToExcludeValidationException ProductLinesToExcludeValidationException)
        {
            return BadRequest(ProductLinesToExcludeValidationException.InnerException);
        }
        catch (ProductLinesToExcludeDependencyValidationException ProductLinesToExcludeDependencyValidationException)
            when (ProductLinesToExcludeDependencyValidationException.InnerException is AlreadyExistsProductLinesToExcludeException)
        {
            return Conflict(ProductLinesToExcludeDependencyValidationException.InnerException);
        }
        catch (ProductLinesToExcludeDependencyValidationException ProductLinesToExcludeDependencyValidationException)
        {
            return BadRequest(ProductLinesToExcludeDependencyValidationException.InnerException);
        }
        catch (ProductLinesToExcludeDependencyException ProductLinesToExcludeValidationException)
        {
            return InternalServerError(ProductLinesToExcludeValidationException);
        }
        catch (ProductLinesToExcludeServiceException ProductLinesToExcludeServiceException)
        {
            return InternalServerError(ProductLinesToExcludeServiceException);
        }
    }


    [HttpGet]
    public async ValueTask<ActionResult<IQueryable<ProductLinesToExclude>>> GetAllProductLinesToExcludes()
    {
        try
        {
            IQueryable<ProductLinesToExclude> retrievedProductLinesToExcludes =
                await this.ProductLinesToExcludeService.RetrieveAllProductLinesToExcludesAsync();

            return Ok(retrievedProductLinesToExcludes);
        }
        catch (ProductLinesToExcludeDependencyException ProductLinesToExcludeDependencyException)
        {
            return InternalServerError(ProductLinesToExcludeDependencyException);
        }
        catch (ProductLinesToExcludeServiceException ProductLinesToExcludeServiceException)
        {
            return InternalServerError(ProductLinesToExcludeServiceException);
        }
    }

    [HttpGet("{id}")]
    public async ValueTask<ActionResult<ProductLinesToExclude>> GetProductLinesToExcludeByIdAsync(Guid id)
    {
        try
        {
            ProductLinesToExclude ProductLinesToExclude = await this.ProductLinesToExcludeService.RetrieveProductLinesToExcludeByIdAsync(id);

            return Ok(ProductLinesToExclude);
        }
        catch (ProductLinesToExcludeValidationException ProductLinesToExcludeValidationException)
            when (ProductLinesToExcludeValidationException.InnerException is NotFoundProductLinesToExcludeException)
        {
            return NotFound(ProductLinesToExcludeValidationException.InnerException);
        }
        catch (ProductLinesToExcludeValidationException ProductLinesToExcludeValidationException)
        {
            return BadRequest(ProductLinesToExcludeValidationException.InnerException);
        }
        catch (ProductLinesToExcludeDependencyException ProductLinesToExcludeDependencyException)
        {
            return InternalServerError(ProductLinesToExcludeDependencyException);
        }
        catch (ProductLinesToExcludeServiceException ProductLinesToExcludeServiceException)
        {
            return InternalServerError(ProductLinesToExcludeServiceException);
        }
    }

    [HttpPut]
    public async ValueTask<ActionResult<ProductLinesToExclude>> PutProductLinesToExcludeAsync(ProductLinesToExclude ProductLinesToExclude)
    {
        try
        {
            ProductLinesToExclude modifiedProductLinesToExclude =
                await this.ProductLinesToExcludeService.ModifyProductLinesToExcludeAsync(ProductLinesToExclude);

            return Ok(modifiedProductLinesToExclude);
        }
        catch (ProductLinesToExcludeValidationException ProductLinesToExcludeValidationException)
            when (ProductLinesToExcludeValidationException.InnerException is NotFoundProductLinesToExcludeException)
        {
            return NotFound(ProductLinesToExcludeValidationException.InnerException);
        }
        catch (ProductLinesToExcludeValidationException ProductLinesToExcludeValidationException)
        {
            return BadRequest(ProductLinesToExcludeValidationException.InnerException);
        }
        catch (ProductLinesToExcludeDependencyValidationException ProductLinesToExcludeDependencyValidationException)
           when (ProductLinesToExcludeDependencyValidationException.InnerException is AlreadyExistsProductLinesToExcludeException)
        {
            return Conflict(ProductLinesToExcludeDependencyValidationException.InnerException);
        }
        catch (ProductLinesToExcludeDependencyException ProductLinesToExcludeDependencyException)
        {
            return InternalServerError(ProductLinesToExcludeDependencyException);
        }
        catch (ProductLinesToExcludeServiceException ProductLinesToExcludeServiceException)
        {
            return InternalServerError(ProductLinesToExcludeServiceException);
        }
    }

    [HttpDelete("{id}")]
    public async ValueTask<ActionResult<ProductLinesToExclude>> DeleteProductLinesToExcludeByIdAsync(Guid id)
    {
        try
        {
            ProductLinesToExclude deletedProductLinesToExclude =
                await this.ProductLinesToExcludeService.RemoveProductLinesToExcludeByIdAsync(id);

            return Ok(deletedProductLinesToExclude);
        }
        catch (ProductLinesToExcludeValidationException ProductLinesToExcludeValidationException)
            when (ProductLinesToExcludeValidationException.InnerException is NotFoundProductLinesToExcludeException)
        {
            return NotFound(ProductLinesToExcludeValidationException.InnerException);
        }
        catch (ProductLinesToExcludeValidationException ProductLinesToExcludeValidationException)
        {
            return BadRequest(ProductLinesToExcludeValidationException.InnerException);
        }
        catch (ProductLinesToExcludeDependencyValidationException ProductLinesToExcludeDependencyValidationException)
            when (ProductLinesToExcludeDependencyValidationException.InnerException is LockedProductLinesToExcludeException)
        {
            return Locked(ProductLinesToExcludeDependencyValidationException.InnerException);
        }
        catch (ProductLinesToExcludeDependencyValidationException ProductLinesToExcludeDependencyValidationException)
        {
            return BadRequest(ProductLinesToExcludeDependencyValidationException);
        }
        catch (ProductLinesToExcludeDependencyException ProductLinesToExcludeDependencyException)
        {
            return InternalServerError(ProductLinesToExcludeDependencyException);
        }
        catch (ProductLinesToExcludeServiceException ProductLinesToExcludeServiceException)
        {
            return InternalServerError(ProductLinesToExcludeServiceException);
        }
    }
}
