// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ProductLinesToExcludes.Exceptions;

public class ProductLinesToExcludeServiceException : Xeption
{
    public ProductLinesToExcludeServiceException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}