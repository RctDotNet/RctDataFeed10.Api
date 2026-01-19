// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Manufacturers.Exceptions;

public class ManufacturerValidationException : Xeption
{
    public ManufacturerValidationException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}