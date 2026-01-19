// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ProductLinesToExcludes.Exceptions;

public class InvalidProductLinesToExcludeException : Xeption
{
    public InvalidProductLinesToExcludeException(string message)
        : base(message)
    { }
}