// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ProductLines.Exceptions;

public class FailedStorageProductLineException : Xeption
{
    public FailedStorageProductLineException(string message, Exception innerException)
        : base(message, innerException)
    { }
}