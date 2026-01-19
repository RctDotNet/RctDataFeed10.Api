// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ProductLinesToExcludes.Exceptions;

public class ProductLinesToExcludeValidationException : Xeption
{
    public ProductLinesToExcludeValidationException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}