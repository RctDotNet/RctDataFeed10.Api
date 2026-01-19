// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ProductLinesToExcludes.Exceptions;

public class FailedOperationProductLinesToExcludeException : Xeption
{
    public FailedOperationProductLinesToExcludeException(string message, Exception innerException)
        : base(message, innerException)
    { }
}