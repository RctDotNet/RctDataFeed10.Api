// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ProductLines.Exceptions;

public class ProductLineValidationException : Xeption
{
    public ProductLineValidationException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}