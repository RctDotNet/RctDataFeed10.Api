// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Mvc;

using RctDataFeed10.Api.Models.Foundations.ProductLines;
using RctDataFeed10.Api.Models.Foundations.ProductLines.Exceptions;
using RctDataFeed10.Api.Services.Foundations.ProductLines;

using RESTFulSense.Controllers;

namespace RctDataFeed10.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class ProductLinesController : RESTFulController
{
    private readonly IProductLineService ProductLineService;

    public ProductLinesController(IProductLineService ProductLineService) =>
        this.ProductLineService = ProductLineService;

    [HttpPost]
    public async ValueTask<ActionResult<ProductLine>> PostProductLineAsync(ProductLine productLine)
    {
        try
        {
            ProductLine addedProductLine =
                await this.ProductLineService.AddProductLineAsync(productLine);

            return Created(addedProductLine);
        }
        catch (ProductLineValidationException productLineValidationException)
        {
            return BadRequest(productLineValidationException.InnerException);
        }
        catch (ProductLineDependencyValidationException productLineDependencyValidationException)
            when (productLineDependencyValidationException.InnerException is AlreadyExistsProductLineException)
        {
            return Conflict(productLineDependencyValidationException.InnerException);
        }
        catch (ProductLineDependencyValidationException productLineDependencyValidationException)
        {
            return BadRequest(productLineDependencyValidationException.InnerException);
        }
        catch (ProductLineDependencyException productLineValidationException)
        {
            return InternalServerError(productLineValidationException);
        }
        catch (ProductLineServiceException productLineServiceException)
        {
            return InternalServerError(productLineServiceException);
        }
    }


    [HttpGet]
    public async ValueTask<ActionResult<IQueryable<ProductLine>>> GetAllProductLines()
    {
        try
        {
            IQueryable<ProductLine> retrievedProductLines =
                await this.ProductLineService.RetrieveAllProductLinesAsync();

            return Ok(retrievedProductLines);
        }
        catch (ProductLineDependencyException ProductLineDependencyException)
        {
            return InternalServerError(ProductLineDependencyException);
        }
        catch (ProductLineServiceException ProductLineServiceException)
        {
            return InternalServerError(ProductLineServiceException);
        }
    }

    [HttpGet("{id}")]
    public async ValueTask<ActionResult<ProductLine>> GetProductLineByIdAsync(Guid id)
    {
        try
        {
            ProductLine ProductLine = await this.ProductLineService.RetrieveProductLineByIdAsync(id);

            return Ok(ProductLine);
        }
        catch (ProductLineValidationException ProductLineValidationException)
            when (ProductLineValidationException.InnerException is NotFoundProductLineException)
        {
            return NotFound(ProductLineValidationException.InnerException);
        }
        catch (ProductLineValidationException ProductLineValidationException)
        {
            return BadRequest(ProductLineValidationException.InnerException);
        }
        catch (ProductLineDependencyException ProductLineDependencyException)
        {
            return InternalServerError(ProductLineDependencyException);
        }
        catch (ProductLineServiceException ProductLineServiceException)
        {
            return InternalServerError(ProductLineServiceException);
        }
    }

    [HttpPut]
    public async ValueTask<ActionResult<ProductLine>> PutProductLineAsync(ProductLine productLine)
    {
        try
        {
            ProductLine modifiedProductLine =
                await this.ProductLineService.ModifyProductLineAsync(productLine);

            return Ok(modifiedProductLine);
        }
        catch (ProductLineValidationException ProductLineValidationException)
            when (ProductLineValidationException.InnerException is NotFoundProductLineException)
        {
            return NotFound(ProductLineValidationException.InnerException);
        }
        catch (ProductLineValidationException ProductLineValidationException)
        {
            return BadRequest(ProductLineValidationException.InnerException);
        }
        catch (ProductLineDependencyValidationException ProductLineDependencyValidationException)
           when (ProductLineDependencyValidationException.InnerException is AlreadyExistsProductLineException)
        {
            return Conflict(ProductLineDependencyValidationException.InnerException);
        }
        catch (ProductLineDependencyException ProductLineDependencyException)
        {
            return InternalServerError(ProductLineDependencyException);
        }
        catch (ProductLineServiceException ProductLineServiceException)
        {
            return InternalServerError(ProductLineServiceException);
        }
    }

    [HttpDelete("{id}")]
    public async ValueTask<ActionResult<ProductLine>> DeleteProductLineByIdAsync(Guid id)
    {
        try
        {
            ProductLine deletedProductLine =
                await this.ProductLineService.RemoveProductLineByIdAsync(id);

            return Ok(deletedProductLine);
        }
        catch (ProductLineValidationException ProductLineValidationException)
            when (ProductLineValidationException.InnerException is NotFoundProductLineException)
        {
            return NotFound(ProductLineValidationException.InnerException);
        }
        catch (ProductLineValidationException ProductLineValidationException)
        {
            return BadRequest(ProductLineValidationException.InnerException);
        }
        catch (ProductLineDependencyValidationException ProductLineDependencyValidationException)
            when (ProductLineDependencyValidationException.InnerException is LockedProductLineException)
        {
            return Locked(ProductLineDependencyValidationException.InnerException);
        }
        catch (ProductLineDependencyValidationException ProductLineDependencyValidationException)
        {
            return BadRequest(ProductLineDependencyValidationException);
        }
        catch (ProductLineDependencyException ProductLineDependencyException)
        {
            return InternalServerError(ProductLineDependencyException);
        }
        catch (ProductLineServiceException ProductLineServiceException)
        {
            return InternalServerError(ProductLineServiceException);
        }
    }
}
