// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ProductLinesToExcludes.Exceptions;

public class ProductLinesToExcludeDependencyException : Xeption
{
    public ProductLinesToExcludeDependencyException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}