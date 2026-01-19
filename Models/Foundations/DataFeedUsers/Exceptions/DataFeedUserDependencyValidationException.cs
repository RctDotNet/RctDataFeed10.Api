// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.DataFeedUsers.Exceptions;

public class DataFeedUserDependencyValidationException : Xeption
{
    public DataFeedUserDependencyValidationException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}