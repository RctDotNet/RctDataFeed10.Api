// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.RegisteredUsers.Exceptions;

public class RegisteredUserServiceException : Xeption
{
    public RegisteredUserServiceException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}