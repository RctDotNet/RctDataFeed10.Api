// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.ComponentModel.DataAnnotations;

namespace RctDataFeed10.Api.Models.Foundations.WarpCategories;

public partial class WarpCategory
{
    [Required] public Guid Id { get; set; }
    [MaxLength(50)][Required] public required string Description { get; set; }
}
