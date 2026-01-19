// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Pillars.Exceptions;

public class FailedOperationPillarException : Xeption
{
    public FailedOperationPillarException(string message, Exception innerException)
        : base(message, innerException)
    { }
}