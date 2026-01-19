// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.Collections;

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ProductToExcludes.Exceptions;

public class AlreadyExistsProductToExcludeException : Xeption
{
    public AlreadyExistsProductToExcludeException(string message, Exception innerException, IDictionary data)
        : base(message, innerException, data)
    { }
}