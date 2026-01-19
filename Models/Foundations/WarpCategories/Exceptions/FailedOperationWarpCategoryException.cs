// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.WarpCategories.Exceptions;

public class FailedOperationWarpCategoryException : Xeption
{
    public FailedOperationWarpCategoryException(string message, Exception innerException)
        : base(message, innerException)
    { }
}