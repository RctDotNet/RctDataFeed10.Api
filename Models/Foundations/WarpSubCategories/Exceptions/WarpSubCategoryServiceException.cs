// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.WarpSubCategories.Exceptions;

public class WarpSubCategoryServiceException : Xeption
{
    public WarpSubCategoryServiceException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}