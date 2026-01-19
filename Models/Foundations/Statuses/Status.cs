// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.ComponentModel.DataAnnotations;

namespace RctDataFeed10.Api.Models.Foundations.Statuses;

public partial class Status
{
    [Required] public Guid Id { get; set; }
    [MaxLength(50)][Required] public required string StudioId { get; set; }
    [MaxLength(50)][Required] public required string Description { get; set; }
    [MaxLength(50)][Required] public required string CategoryId { get; set; }
    [MaxLength(50)] public required string Category { get; set; }
}
