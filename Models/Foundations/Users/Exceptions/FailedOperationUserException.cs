// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Users.Exceptions;

public class FailedOperationUserException : Xeption
{
    public FailedOperationUserException(string message, Exception innerException)
        : base(message, innerException)
    { }
}