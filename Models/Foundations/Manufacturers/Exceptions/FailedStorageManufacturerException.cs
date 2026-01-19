// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Manufacturers.Exceptions;

public class FailedStorageManufacturerException : Xeption
{
    public FailedStorageManufacturerException(string message, Exception innerException)
        : base(message, innerException)
    { }
}