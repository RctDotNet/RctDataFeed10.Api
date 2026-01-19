// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Statuses.Exceptions;

public class LockedStatusException : Xeption
{
    public LockedStatusException(string message, Exception innerException)
        : base(message, innerException)
    { }
}