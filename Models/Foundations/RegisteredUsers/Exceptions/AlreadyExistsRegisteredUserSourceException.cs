// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.Collections;

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.RegisteredUsers.Exceptions;

public class AlreadyExistsRegisteredUserException : Xeption
{
    public AlreadyExistsRegisteredUserException(string message, Exception innerException, IDictionary data)
        : base(message, innerException, data)
    { }
}