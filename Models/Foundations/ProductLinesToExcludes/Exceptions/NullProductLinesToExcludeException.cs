// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ProductLinesToExcludes.Exceptions;

public class NullProductLinesToExcludeException : Xeption
{
    public NullProductLinesToExcludeException(string message)
        : base(message)
    { }
}