// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.ComponentModel.DataAnnotations;

namespace RctDataFeed10.Api.Models.Foundations.ProductLinesToExcludes;

public partial class ProductLinesToExclude
{
    [Required] public Guid Id { get; set; }
    [MaxLength(50)][Required] public string Description { get; set; } = string.Empty;
}
