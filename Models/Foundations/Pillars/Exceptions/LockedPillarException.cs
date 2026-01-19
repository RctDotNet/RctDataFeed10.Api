// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Pillars.Exceptions;

public class LockedPillarException : Xeption
{
    public LockedPillarException(string message, Exception innerException)
        : base(message, innerException)
    { }
}