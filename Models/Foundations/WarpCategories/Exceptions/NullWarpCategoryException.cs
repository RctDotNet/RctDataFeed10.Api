// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.WarpCategories.Exceptions;

public class NullWarpCategoryException : Xeption
{
    public NullWarpCategoryException(string message)
        : base(message)
    { }
}