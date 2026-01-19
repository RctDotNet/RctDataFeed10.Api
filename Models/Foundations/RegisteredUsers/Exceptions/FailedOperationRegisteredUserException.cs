// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.RegisteredUsers.Exceptions;

public class FailedOperationRegisteredUserException : Xeption
{
    public FailedOperationRegisteredUserException(string message, Exception innerException)
        : base(message, innerException)
    { }
}