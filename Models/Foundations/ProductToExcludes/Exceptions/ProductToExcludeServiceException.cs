// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ProductToExcludes.Exceptions;

public class ProductToExcludeServiceException : Xeption
{
    public ProductToExcludeServiceException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}