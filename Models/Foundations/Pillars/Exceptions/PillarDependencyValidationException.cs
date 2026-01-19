// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Pillars.Exceptions;

public class PillarDependencyValidationException : Xeption
{
    public PillarDependencyValidationException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}