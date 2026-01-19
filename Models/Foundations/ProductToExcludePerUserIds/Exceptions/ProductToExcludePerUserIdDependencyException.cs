// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ProductToExcludePerUserIds.Exceptions;

public class ProductToExcludePerUserIdDependencyException : Xeption
{
    public ProductToExcludePerUserIdDependencyException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}