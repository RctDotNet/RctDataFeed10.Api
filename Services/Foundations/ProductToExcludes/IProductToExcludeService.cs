// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.ProductToExcludes;

namespace RctDataFeed10.Api.Services.Foundations.ProductToExcludes;

public partial interface IProductToExcludeService
{
    ValueTask<ProductToExclude> AddProductToExcludeAsync(ProductToExclude ProductToExclude);
    ValueTask<ProductToExclude> RetrieveProductToExcludeByIdAsync(Guid id);
    ValueTask<IQueryable<ProductToExclude>> RetrieveAllProductToExcludesAsync();
    ValueTask<ProductToExclude> ModifyProductToExcludeAsync(ProductToExclude ProductToExclude);
    ValueTask<ProductToExclude> RemoveProductToExcludeByIdAsync(Guid id);
}
