// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.Collections;

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.People.Exceptions;

public class AlreadyExistsPersonException : Xeption
{
    public AlreadyExistsPersonException(string message, Exception innerException, IDictionary data)
        : base(message, innerException, data)
    { }
}