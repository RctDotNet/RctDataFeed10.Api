// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ProductToExcludes.Exceptions;

public class InvalidProductToExcludeException : Xeption
{
    public InvalidProductToExcludeException(string message)
        : base(message)
    { }
}