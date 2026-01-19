// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.WarpSubClasses.Exceptions;

public class WarpSubClassDependencyException : Xeption
{
    public WarpSubClassDependencyException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}