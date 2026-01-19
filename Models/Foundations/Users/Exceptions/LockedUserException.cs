// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Users.Exceptions;

public class LockedUserException : Xeption
{
    public LockedUserException(string message, Exception innerException)
        : base(message, innerException)
    { }
}