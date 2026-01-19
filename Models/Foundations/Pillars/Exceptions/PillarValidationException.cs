// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Pillars.Exceptions;

public class PillarValidationException : Xeption
{
    public PillarValidationException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}