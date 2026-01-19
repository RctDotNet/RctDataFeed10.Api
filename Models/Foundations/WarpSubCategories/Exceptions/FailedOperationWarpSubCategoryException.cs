// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.WarpSubCategories.Exceptions;

public class FailedOperationWarpSubCategoryException : Xeption
{
    public FailedOperationWarpSubCategoryException(string message, Exception innerException)
        : base(message, innerException)
    { }
}