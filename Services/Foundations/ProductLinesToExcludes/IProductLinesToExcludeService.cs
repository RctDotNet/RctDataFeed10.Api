// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.ProductLinesToExcludes;

namespace RctDataFeed10.Api.Services.Foundations.ProductLinesToExcludes;

public partial interface IProductLinesToExcludeService
{
    ValueTask<ProductLinesToExclude> AddProductLinesToExcludeAsync(ProductLinesToExclude ProductLinesToExclude);
    ValueTask<ProductLinesToExclude> RetrieveProductLinesToExcludeByIdAsync(Guid id);
    ValueTask<IQueryable<ProductLinesToExclude>> RetrieveAllProductLinesToExcludesAsync();
    ValueTask<ProductLinesToExclude> ModifyProductLinesToExcludeAsync(ProductLinesToExclude ProductLinesToExclude);
    ValueTask<ProductLinesToExclude> RemoveProductLinesToExcludeByIdAsync(Guid id);
}
