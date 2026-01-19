// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.ProductLines;

namespace RctDataFeed10.Api.Services.Foundations.ProductLines;

public partial interface IProductLineService
{
    ValueTask<ProductLine> AddProductLineAsync(ProductLine productLine);
    ValueTask<ProductLine> RetrieveProductLineByIdAsync(Guid id);
    ValueTask<IQueryable<ProductLine>> RetrieveAllProductLinesAsync();
    ValueTask<ProductLine> ModifyProductLineAsync(ProductLine productLine);
    ValueTask<ProductLine> RemoveProductLineByIdAsync(Guid id);
}
