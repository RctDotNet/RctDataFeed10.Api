// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.RegisteredUsers.Exceptions;

public class RegisteredUserDependencyException : Xeption
{
    public RegisteredUserDependencyException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}