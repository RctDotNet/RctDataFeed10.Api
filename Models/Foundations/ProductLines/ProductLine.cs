// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.ComponentModel.DataAnnotations;

namespace RctDataFeed10.Api.Models.Foundations.ProductLines;

public partial class ProductLine
{
    [Required] public Guid Id { get; set; }
    [Required] public int StudioId { get; set; }
    [MaxLength(50)][Required] public required string Description { get; set; }
    public Guid? PillarId { get; set; }
    public Guid? PersonId { get; set; }
}
