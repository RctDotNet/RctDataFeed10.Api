// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.Collections;

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Pillars.Exceptions;

public class AlreadyExistsPillarException : Xeption
{
    public AlreadyExistsPillarException(string message, Exception innerException, IDictionary data)
        : base(message, innerException, data)
    { }
}