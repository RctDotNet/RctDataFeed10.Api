// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.WarpCategories.Exceptions;

public class FailedStorageWarpCategoryException : Xeption
{
    public FailedStorageWarpCategoryException(string message, Exception innerException)
        : base(message, innerException)
    { }
}