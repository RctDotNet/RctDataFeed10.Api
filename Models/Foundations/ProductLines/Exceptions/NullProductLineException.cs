// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ProductLines.Exceptions;

public class NullProductLineException : Xeption
{
    public NullProductLineException(string message)
        : base(message)
    { }
}