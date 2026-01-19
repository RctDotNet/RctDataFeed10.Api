// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.Collections;

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.WarpSubCategories.Exceptions;

public class AlreadyExistsWarpSubCategoryException : Xeption
{
    public AlreadyExistsWarpSubCategoryException(string message, Exception innerException, IDictionary data)
        : base(message, innerException, data)
    { }
}