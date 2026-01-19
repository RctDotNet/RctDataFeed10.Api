// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ProductLines.Exceptions;

public class InvalidProductLineException : Xeption
{
    public InvalidProductLineException(string message)
        : base(message)
    { }
}