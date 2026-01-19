// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ProductToExcludePerUserIds.Exceptions;

public class FailedStorageProductToExcludePerUserIdException : Xeption
{
    public FailedStorageProductToExcludePerUserIdException(string message, Exception innerException)
        : base(message, innerException)
    { }
}