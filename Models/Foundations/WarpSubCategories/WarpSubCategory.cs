// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.ComponentModel.DataAnnotations;

namespace RctDataFeed10.Api.Models.Foundations.WarpSubCategories;

public partial class WarpSubCategory
{
    [Required] public Guid Id { get; set; }
    [Required] public Guid WarpCategoryId { get; set; }
    [MaxLength(50)][Required] public required string Description { get; set; }
}
