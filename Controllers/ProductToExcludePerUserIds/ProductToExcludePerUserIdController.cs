// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Mvc;

using RctDataFeed10.Api.Models.Foundations.ProductToExcludePerUserIds;
using RctDataFeed10.Api.Models.Foundations.ProductToExcludePerUserIds.Exceptions;
using RctDataFeed10.Api.Services.Foundations.ProductToExcludePerUserIds;

using RESTFulSense.Controllers;

namespace RctDataFeed10.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductToExcludePerUserIdsController : RESTFulController
{
    private readonly IProductToExcludePerUserIdService ProductToExcludePerUserIdService;

    public ProductToExcludePerUserIdsController(IProductToExcludePerUserIdService ProductToExcludePerUserIdService) =>
        this.ProductToExcludePerUserIdService = ProductToExcludePerUserIdService;

    [HttpPost]
    public async ValueTask<ActionResult<ProductToExcludePerUserId>> PostProductToExcludePerUserIdAsync(ProductToExcludePerUserId ProductToExcludePerUserId)
    {
        try
        {
            ProductToExcludePerUserId addedProductToExcludePerUserId =
                await this.ProductToExcludePerUserIdService.AddProductToExcludePerUserIdAsync(ProductToExcludePerUserId);

            return Created(addedProductToExcludePerUserId);
        }
        catch (ProductToExcludePerUserIdValidationException ProductToExcludePerUserIdValidationException)
        {
            return BadRequest(ProductToExcludePerUserIdValidationException.InnerException);
        }
        catch (ProductToExcludePerUserIdDependencyValidationException ProductToExcludePerUserIdDependencyValidationException)
            when (ProductToExcludePerUserIdDependencyValidationException.InnerException is AlreadyExistsProductToExcludePerUserIdException)
        {
            return Conflict(ProductToExcludePerUserIdDependencyValidationException.InnerException);
        }
        catch (ProductToExcludePerUserIdDependencyValidationException ProductToExcludePerUserIdDependencyValidationException)
        {
            return BadRequest(ProductToExcludePerUserIdDependencyValidationException.InnerException);
        }
        catch (ProductToExcludePerUserIdDependencyException ProductToExcludePerUserIdValidationException)
        {
            return InternalServerError(ProductToExcludePerUserIdValidationException);
        }
        catch (ProductToExcludePerUserIdServiceException ProductToExcludePerUserIdServiceException)
        {
            return InternalServerError(ProductToExcludePerUserIdServiceException);
        }
    }


    [HttpGet]
    public async ValueTask<ActionResult<IQueryable<ProductToExcludePerUserId>>> GetAllProductToExcludePerUserIds()
    {
        try
        {
            IQueryable<ProductToExcludePerUserId> retrievedProductToExcludePerUserIds =
                await this.ProductToExcludePerUserIdService.RetrieveAllProductToExcludePerUserIdsAsync();

            return Ok(retrievedProductToExcludePerUserIds);
        }
        catch (ProductToExcludePerUserIdDependencyException ProductToExcludePerUserIdDependencyException)
        {
            return InternalServerError(ProductToExcludePerUserIdDependencyException);
        }
        catch (ProductToExcludePerUserIdServiceException ProductToExcludePerUserIdServiceException)
        {
            return InternalServerError(ProductToExcludePerUserIdServiceException);
        }
    }

    [HttpGet("{id}")]
    public async ValueTask<ActionResult<ProductToExcludePerUserId>> GetProductToExcludePerUserIdByIdAsync(Guid id)
    {
        try
        {
            ProductToExcludePerUserId ProductToExcludePerUserId = await this.ProductToExcludePerUserIdService.RetrieveProductToExcludePerUserIdByIdAsync(id);

            return Ok(ProductToExcludePerUserId);
        }
        catch (ProductToExcludePerUserIdValidationException ProductToExcludePerUserIdValidationException)
            when (ProductToExcludePerUserIdValidationException.InnerException is NotFoundProductToExcludePerUserIdException)
        {
            return NotFound(ProductToExcludePerUserIdValidationException.InnerException);
        }
        catch (ProductToExcludePerUserIdValidationException ProductToExcludePerUserIdValidationException)
        {
            return BadRequest(ProductToExcludePerUserIdValidationException.InnerException);
        }
        catch (ProductToExcludePerUserIdDependencyException ProductToExcludePerUserIdDependencyException)
        {
            return InternalServerError(ProductToExcludePerUserIdDependencyException);
        }
        catch (ProductToExcludePerUserIdServiceException ProductToExcludePerUserIdServiceException)
        {
            return InternalServerError(ProductToExcludePerUserIdServiceException);
        }
    }

    [HttpPut]
    public async ValueTask<ActionResult<ProductToExcludePerUserId>> PutProductToExcludePerUserIdAsync(ProductToExcludePerUserId ProductToExcludePerUserId)
    {
        try
        {
            ProductToExcludePerUserId modifiedProductToExcludePerUserId =
                await this.ProductToExcludePerUserIdService.ModifyProductToExcludePerUserIdAsync(ProductToExcludePerUserId);

            return Ok(modifiedProductToExcludePerUserId);
        }
        catch (ProductToExcludePerUserIdValidationException ProductToExcludePerUserIdValidationException)
            when (ProductToExcludePerUserIdValidationException.InnerException is NotFoundProductToExcludePerUserIdException)
        {
            return NotFound(ProductToExcludePerUserIdValidationException.InnerException);
        }
        catch (ProductToExcludePerUserIdValidationException ProductToExcludePerUserIdValidationException)
        {
            return BadRequest(ProductToExcludePerUserIdValidationException.InnerException);
        }
        catch (ProductToExcludePerUserIdDependencyValidationException ProductToExcludePerUserIdDependencyValidationException)
           when (ProductToExcludePerUserIdDependencyValidationException.InnerException is AlreadyExistsProductToExcludePerUserIdException)
        {
            return Conflict(ProductToExcludePerUserIdDependencyValidationException.InnerException);
        }
        catch (ProductToExcludePerUserIdDependencyException ProductToExcludePerUserIdDependencyException)
        {
            return InternalServerError(ProductToExcludePerUserIdDependencyException);
        }
        catch (ProductToExcludePerUserIdServiceException ProductToExcludePerUserIdServiceException)
        {
            return InternalServerError(ProductToExcludePerUserIdServiceException);
        }
    }

    [HttpDelete("{id}")]
    public async ValueTask<ActionResult<ProductToExcludePerUserId>> DeleteProductToExcludePerUserIdByIdAsync(Guid id)
    {
        try
        {
            ProductToExcludePerUserId deletedProductToExcludePerUserId =
                await this.ProductToExcludePerUserIdService.RemoveProductToExcludePerUserIdByIdAsync(id);

            return Ok(deletedProductToExcludePerUserId);
        }
        catch (ProductToExcludePerUserIdValidationException ProductToExcludePerUserIdValidationException)
            when (ProductToExcludePerUserIdValidationException.InnerException is NotFoundProductToExcludePerUserIdException)
        {
            return NotFound(ProductToExcludePerUserIdValidationException.InnerException);
        }
        catch (ProductToExcludePerUserIdValidationException ProductToExcludePerUserIdValidationException)
        {
            return BadRequest(ProductToExcludePerUserIdValidationException.InnerException);
        }
        catch (ProductToExcludePerUserIdDependencyValidationException ProductToExcludePerUserIdDependencyValidationException)
            when (ProductToExcludePerUserIdDependencyValidationException.InnerException is LockedProductToExcludePerUserIdException)
        {
            return Locked(ProductToExcludePerUserIdDependencyValidationException.InnerException);
        }
        catch (ProductToExcludePerUserIdDependencyValidationException ProductToExcludePerUserIdDependencyValidationException)
        {
            return BadRequest(ProductToExcludePerUserIdDependencyValidationException);
        }
        catch (ProductToExcludePerUserIdDependencyException ProductToExcludePerUserIdDependencyException)
        {
            return InternalServerError(ProductToExcludePerUserIdDependencyException);
        }
        catch (ProductToExcludePerUserIdServiceException ProductToExcludePerUserIdServiceException)
        {
            return InternalServerError(ProductToExcludePerUserIdServiceException);
        }
    }
}
