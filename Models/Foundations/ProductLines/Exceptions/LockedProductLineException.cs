// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ProductLines.Exceptions;

public class LockedProductLineException : Xeption
{
    public LockedProductLineException(string message, Exception innerException)
        : base(message, innerException)
    { }
}