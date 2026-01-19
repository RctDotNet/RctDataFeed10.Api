// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.Collections;

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ProductToExcludePerUserIds.Exceptions;

public class AlreadyExistsProductToExcludePerUserIdException : Xeption
{
    public AlreadyExistsProductToExcludePerUserIdException(string message, Exception innerException, IDictionary data)
        : base(message, innerException, data)
    { }
}