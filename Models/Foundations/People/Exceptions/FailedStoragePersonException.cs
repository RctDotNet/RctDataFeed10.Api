// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.People.Exceptions;

public class FailedStoragePersonException : Xeption
{
    public FailedStoragePersonException(string message, Exception innerException)
        : base(message, innerException)
    { }
}