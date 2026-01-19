// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Users.Exceptions;

public class NotFoundUserException : Xeption
{
    public NotFoundUserException(string message)
        : base(message)
    { }
}