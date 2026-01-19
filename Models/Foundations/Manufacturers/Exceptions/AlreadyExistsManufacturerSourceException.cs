// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.Collections;

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Manufacturers.Exceptions;

public class AlreadyExistsManufacturerException : Xeption
{
    public AlreadyExistsManufacturerException(string message, Exception innerException, IDictionary data)
        : base(message, innerException, data)
    { }
}