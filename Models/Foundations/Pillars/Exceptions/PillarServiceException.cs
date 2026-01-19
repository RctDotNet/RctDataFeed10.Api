// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Pillars.Exceptions;

public class PillarServiceException : Xeption
{
    public PillarServiceException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}