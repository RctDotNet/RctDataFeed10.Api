// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.RegisteredUsers.Exceptions;

public class InvalidRegisteredUserException : Xeption
{
    public InvalidRegisteredUserException(string message)
        : base(message)
    { }
}