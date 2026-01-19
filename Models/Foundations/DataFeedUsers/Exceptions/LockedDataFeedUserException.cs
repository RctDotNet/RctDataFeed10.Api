// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.DataFeedUsers.Exceptions;

public class LockedDataFeedUserException : Xeption
{
    public LockedDataFeedUserException(string message, Exception innerException)
        : base(message, innerException)
    { }
}