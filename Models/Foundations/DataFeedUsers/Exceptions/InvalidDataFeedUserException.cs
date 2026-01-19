// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.DataFeedUsers.Exceptions;

public class InvalidDataFeedUserException : Xeption
{
    public InvalidDataFeedUserException(string message)
        : base(message)
    { }
}