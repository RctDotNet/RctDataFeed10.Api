// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Statuses.Exceptions;

public class StatusValidationException : Xeption
{
    public StatusValidationException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}