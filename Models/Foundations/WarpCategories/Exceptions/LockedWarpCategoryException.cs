// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.WarpCategories.Exceptions;

public class LockedWarpCategoryException : Xeption
{
    public LockedWarpCategoryException(string message, Exception innerException)
        : base(message, innerException)
    { }
}