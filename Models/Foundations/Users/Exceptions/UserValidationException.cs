// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Users.Exceptions;

public class UserValidationException : Xeption
{
    public UserValidationException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}