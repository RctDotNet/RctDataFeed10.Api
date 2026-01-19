// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.ComponentModel.DataAnnotations;

namespace RctDataFeed10.Api.Models.Foundations.WarpSubClasses;

public partial class WarpSubClass
{
    [Required] public Guid Id { get; set; }
    [MaxLength(50)][Required] public required string SubClassId { get; set; }
    [MaxLength(100)][Required] public required string SubClass { get; set; }
    [MaxLength(50)][Required] public required string SubCategory { get; set; }
    [MaxLength(50)][Required] public required string Category { get; set; }
    public Guid? WarpCategoryId { get; set; }
    public Guid? WarpSubCategoryId { get; set; }
}
