// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Manufacturers.Exceptions;

public class NotFoundManufacturerException : Xeption
{
    public NotFoundManufacturerException(string message)
        : base(message)
    { }
}