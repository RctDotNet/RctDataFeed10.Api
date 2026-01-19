// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.People.Exceptions;

public class InvalidPersonException : Xeption
{
    public InvalidPersonException(string message)
        : base(message)
    { }
}