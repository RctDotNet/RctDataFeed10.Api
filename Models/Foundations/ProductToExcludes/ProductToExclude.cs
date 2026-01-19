// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.ComponentModel.DataAnnotations;

namespace RctDataFeed10.Api.Models.Foundations.ProductToExcludes;

public partial class ProductToExclude
{
    [Required] public Guid Id { get; set; }
    [MaxLength(64)][Required] public string Code { get; set; } = string.Empty;
}
