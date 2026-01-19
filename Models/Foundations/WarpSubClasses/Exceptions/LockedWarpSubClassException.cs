// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.WarpSubClasses.Exceptions;

public class LockedWarpSubClassException : Xeption
{
    public LockedWarpSubClassException(string message, Exception innerException)
        : base(message, innerException)
    { }
}