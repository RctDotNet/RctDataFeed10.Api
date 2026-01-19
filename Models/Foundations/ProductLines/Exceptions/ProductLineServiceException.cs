// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ProductLines.Exceptions;

public class ProductLineServiceException : Xeption
{
    public ProductLineServiceException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}