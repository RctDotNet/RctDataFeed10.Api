// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.WarpSubClasses.Exceptions;

public class WarpSubClassValidationException : Xeption
{
    public WarpSubClassValidationException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}