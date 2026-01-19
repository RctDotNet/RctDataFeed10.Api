// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ProductLines.Exceptions;

public class NotFoundProductLineException : Xeption
{
    public NotFoundProductLineException(string message)
        : base(message)
    { }
}