// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.People.Exceptions;

public class NotFoundPersonException : Xeption
{
    public NotFoundPersonException(string message)
        : base(message)
    { }
}