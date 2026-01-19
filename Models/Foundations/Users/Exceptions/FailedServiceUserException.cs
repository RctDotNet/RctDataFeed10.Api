// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Users.Exceptions;

public class FailedServiceUserException : Xeption
{
    public FailedServiceUserException(string message, Exception innerException)
        : base(message, innerException)
    { }
}