// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Statuses.Exceptions;

public class FailedOperationStatusException : Xeption
{
    public FailedOperationStatusException(string message, Exception innerException)
        : base(message, innerException)
    { }
}