// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ProductToExcludes.Exceptions;

public class FailedStorageProductToExcludeException : Xeption
{
    public FailedStorageProductToExcludeException(string message, Exception innerException)
        : base(message, innerException)
    { }
}