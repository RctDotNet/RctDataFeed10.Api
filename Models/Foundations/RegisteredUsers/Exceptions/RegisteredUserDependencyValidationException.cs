// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.RegisteredUsers.Exceptions;

public class RegisteredUserDependencyValidationException : Xeption
{
    public RegisteredUserDependencyValidationException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}