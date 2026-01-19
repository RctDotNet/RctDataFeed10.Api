// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.WarpSubCategories.Exceptions;

public class NotFoundWarpSubCategoryException : Xeption
{
    public NotFoundWarpSubCategoryException(string message)
        : base(message)
    { }
}