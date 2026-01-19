// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Manufacturers.Exceptions;

public class InvalidManufacturerException : Xeption
{
    public InvalidManufacturerException(string message)
        : base(message)
    { }
}