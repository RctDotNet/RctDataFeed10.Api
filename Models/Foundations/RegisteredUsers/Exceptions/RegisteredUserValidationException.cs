// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.RegisteredUsers.Exceptions;

public class RegisteredUserValidationException : Xeption
{
    public RegisteredUserValidationException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}