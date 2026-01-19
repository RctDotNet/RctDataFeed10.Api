// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.SubCategories.Exceptions;

public class FailedStorageSubCategoryException : Xeption
{
    public FailedStorageSubCategoryException(string message, Exception innerException)
        : base(message, innerException)
    { }
}