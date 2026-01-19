// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.Collections;

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.DataFeedUsers.Exceptions;

public class AlreadyExistsDataFeedUserException : Xeption
{
    public AlreadyExistsDataFeedUserException(string message, Exception innerException, IDictionary data)
        : base(message, innerException, data)
    { }
}