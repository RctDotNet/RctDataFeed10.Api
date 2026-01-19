// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ProductToExcludes.Exceptions;

public class FailedOperationProductToExcludeException : Xeption
{
    public FailedOperationProductToExcludeException(string message, Exception innerException)
        : base(message, innerException)
    { }
}