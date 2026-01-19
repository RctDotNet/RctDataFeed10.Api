// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.WarpSubClasses.Exceptions;

public class InvalidWarpSubClassException : Xeption
{
    public InvalidWarpSubClassException(string message)
        : base(message)
    { }
}