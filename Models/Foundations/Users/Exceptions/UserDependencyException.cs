// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Users.Exceptions;

public class UserDependencyException : Xeption
{
    public UserDependencyException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}