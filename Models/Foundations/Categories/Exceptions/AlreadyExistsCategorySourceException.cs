// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.Collections;

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Categories.Exceptions;

public class AlreadyExistsCategoryException : Xeption
{
    public AlreadyExistsCategoryException(string message, Exception innerException, IDictionary data)
        : base(message, innerException, data)
    { }
}