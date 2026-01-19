// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ProductToExcludePerUserIds.Exceptions;

public class NullProductToExcludePerUserIdException : Xeption
{
    public NullProductToExcludePerUserIdException(string message)
        : base(message)
    { }
}