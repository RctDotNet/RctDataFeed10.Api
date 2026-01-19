// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ProductToExcludes.Exceptions;

public class ProductToExcludeValidationException : Xeption
{
    public ProductToExcludeValidationException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}