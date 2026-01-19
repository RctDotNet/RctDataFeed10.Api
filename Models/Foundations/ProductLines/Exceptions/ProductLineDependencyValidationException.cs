// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ProductLines.Exceptions;

public class ProductLineDependencyValidationException : Xeption
{
    public ProductLineDependencyValidationException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}