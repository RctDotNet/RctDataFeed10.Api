// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.ProductLines;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial interface IStorageBroker
{
    ValueTask<ProductLine> InsertProductLineAsync(ProductLine productLine);
    ValueTask<IQueryable<ProductLine>> SelectAllProductLinesAsync();
    ValueTask<ProductLine?> SelectProductLineByIdAsync(Guid id);
    ValueTask<ProductLine> UpdateProductLineAsync(ProductLine productLine);
    ValueTask<ProductLine> DeleteProductLineAsync(ProductLine productLine);
}
