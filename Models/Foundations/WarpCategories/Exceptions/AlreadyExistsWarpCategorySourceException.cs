// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.Collections;

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.WarpCategories.Exceptions;

public class AlreadyExistsWarpCategoryException : Xeption
{
    public AlreadyExistsWarpCategoryException(string message, Exception innerException, IDictionary data)
        : base(message, innerException, data)
    { }
}