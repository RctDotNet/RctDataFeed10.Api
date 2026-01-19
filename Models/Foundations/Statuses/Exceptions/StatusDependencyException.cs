// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Statuses.Exceptions;

public class StatusDependencyException : Xeption
{
    public StatusDependencyException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}