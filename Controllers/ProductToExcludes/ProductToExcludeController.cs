// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Mvc;

using RctDataFeed10.Api.Models.Foundations.ProductToExcludes;
using RctDataFeed10.Api.Models.Foundations.ProductToExcludes.Exceptions;
using RctDataFeed10.Api.Services.Foundations.ProductToExcludes;

using RESTFulSense.Controllers;

namespace RctDataFeed10.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductToExcludesController : RESTFulController
{
    private readonly IProductToExcludeService ProductToExcludeService;

    public ProductToExcludesController(IProductToExcludeService ProductToExcludeService) =>
        this.ProductToExcludeService = ProductToExcludeService;

    [HttpPost]
    public async ValueTask<ActionResult<ProductToExclude>> PostProductToExcludeAsync(ProductToExclude ProductToExclude)
    {
        try
        {
            ProductToExclude addedProductToExclude =
                await this.ProductToExcludeService.AddProductToExcludeAsync(ProductToExclude);

            return Created(addedProductToExclude);
        }
        catch (ProductToExcludeValidationException ProductToExcludeValidationException)
        {
            return BadRequest(ProductToExcludeValidationException.InnerException);
        }
        catch (ProductToExcludeDependencyValidationException ProductToExcludeDependencyValidationException)
            when (ProductToExcludeDependencyValidationException.InnerException is AlreadyExistsProductToExcludeException)
        {
            return Conflict(ProductToExcludeDependencyValidationException.InnerException);
        }
        catch (ProductToExcludeDependencyValidationException ProductToExcludeDependencyValidationException)
        {
            return BadRequest(ProductToExcludeDependencyValidationException.InnerException);
        }
        catch (ProductToExcludeDependencyException ProductToExcludeValidationException)
        {
            return InternalServerError(ProductToExcludeValidationException);
        }
        catch (ProductToExcludeServiceException ProductToExcludeServiceException)
        {
            return InternalServerError(ProductToExcludeServiceException);
        }
    }


    [HttpGet]
    public async ValueTask<ActionResult<IQueryable<ProductToExclude>>> GetAllProductToExcludes()
    {
        try
        {
            IQueryable<ProductToExclude> retrievedProductToExcludes =
                await this.ProductToExcludeService.RetrieveAllProductToExcludesAsync();

            return Ok(retrievedProductToExcludes);
        }
        catch (ProductToExcludeDependencyException ProductToExcludeDependencyException)
        {
            return InternalServerError(ProductToExcludeDependencyException);
        }
        catch (ProductToExcludeServiceException ProductToExcludeServiceException)
        {
            return InternalServerError(ProductToExcludeServiceException);
        }
    }

    [HttpGet("{id}")]
    public async ValueTask<ActionResult<ProductToExclude>> GetProductToExcludeByIdAsync(Guid id)
    {
        try
        {
            ProductToExclude ProductToExclude = await this.ProductToExcludeService.RetrieveProductToExcludeByIdAsync(id);

            return Ok(ProductToExclude);
        }
        catch (ProductToExcludeValidationException ProductToExcludeValidationException)
            when (ProductToExcludeValidationException.InnerException is NotFoundProductToExcludeException)
        {
            return NotFound(ProductToExcludeValidationException.InnerException);
        }
        catch (ProductToExcludeValidationException ProductToExcludeValidationException)
        {
            return BadRequest(ProductToExcludeValidationException.InnerException);
        }
        catch (ProductToExcludeDependencyException ProductToExcludeDependencyException)
        {
            return InternalServerError(ProductToExcludeDependencyException);
        }
        catch (ProductToExcludeServiceException ProductToExcludeServiceException)
        {
            return InternalServerError(ProductToExcludeServiceException);
        }
    }

    [HttpPut]
    public async ValueTask<ActionResult<ProductToExclude>> PutProductToExcludeAsync(ProductToExclude ProductToExclude)
    {
        try
        {
            ProductToExclude modifiedProductToExclude =
                await this.ProductToExcludeService.ModifyProductToExcludeAsync(ProductToExclude);

            return Ok(modifiedProductToExclude);
        }
        catch (ProductToExcludeValidationException ProductToExcludeValidationException)
            when (ProductToExcludeValidationException.InnerException is NotFoundProductToExcludeException)
        {
            return NotFound(ProductToExcludeValidationException.InnerException);
        }
        catch (ProductToExcludeValidationException ProductToExcludeValidationException)
        {
            return BadRequest(ProductToExcludeValidationException.InnerException);
        }
        catch (ProductToExcludeDependencyValidationException ProductToExcludeDependencyValidationException)
           when (ProductToExcludeDependencyValidationException.InnerException is AlreadyExistsProductToExcludeException)
        {
            return Conflict(ProductToExcludeDependencyValidationException.InnerException);
        }
        catch (ProductToExcludeDependencyException ProductToExcludeDependencyException)
        {
            return InternalServerError(ProductToExcludeDependencyException);
        }
        catch (ProductToExcludeServiceException ProductToExcludeServiceException)
        {
            return InternalServerError(ProductToExcludeServiceException);
        }
    }

    [HttpDelete("{id}")]
    public async ValueTask<ActionResult<ProductToExclude>> DeleteProductToExcludeByIdAsync(Guid id)
    {
        try
        {
            ProductToExclude deletedProductToExclude =
                await this.ProductToExcludeService.RemoveProductToExcludeByIdAsync(id);

            return Ok(deletedProductToExclude);
        }
        catch (ProductToExcludeValidationException ProductToExcludeValidationException)
            when (ProductToExcludeValidationException.InnerException is NotFoundProductToExcludeException)
        {
            return NotFound(ProductToExcludeValidationException.InnerException);
        }
        catch (ProductToExcludeValidationException ProductToExcludeValidationException)
        {
            return BadRequest(ProductToExcludeValidationException.InnerException);
        }
        catch (ProductToExcludeDependencyValidationException ProductToExcludeDependencyValidationException)
            when (ProductToExcludeDependencyValidationException.InnerException is LockedProductToExcludeException)
        {
            return Locked(ProductToExcludeDependencyValidationException.InnerException);
        }
        catch (ProductToExcludeDependencyValidationException ProductToExcludeDependencyValidationException)
        {
            return BadRequest(ProductToExcludeDependencyValidationException);
        }
        catch (ProductToExcludeDependencyException ProductToExcludeDependencyException)
        {
            return InternalServerError(ProductToExcludeDependencyException);
        }
        catch (ProductToExcludeServiceException ProductToExcludeServiceException)
        {
            return InternalServerError(ProductToExcludeServiceException);
        }
    }
}
