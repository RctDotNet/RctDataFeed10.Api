// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ProductLines.Exceptions;

public class FailedServiceProductLineException : Xeption
{
    public FailedServiceProductLineException(string message, Exception innerException)
        : base(message, innerException)
    { }
}