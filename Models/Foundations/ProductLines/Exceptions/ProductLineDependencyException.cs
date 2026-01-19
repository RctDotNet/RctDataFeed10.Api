// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ProductLines.Exceptions;

public class ProductLineDependencyException : Xeption
{
    public ProductLineDependencyException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}