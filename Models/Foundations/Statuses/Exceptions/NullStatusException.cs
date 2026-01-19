// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Statuses.Exceptions;

public class NullStatusException : Xeption
{
    public NullStatusException(string message)
        : base(message)
    { }
}