// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.People.Exceptions;

public class LockedPersonException : Xeption
{
    public LockedPersonException(string message, Exception innerException)
        : base(message, innerException)
    { }
}