// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.ComponentModel.DataAnnotations;

namespace RctDataFeed10.Api.Models.Foundations.Users;

public partial class User
{
    [Required] public Guid Id { get; set; }
    [MaxLength(128)][Required] public required string Displayname { get; set; }
    [MaxLength(128)][Required] public required string Email { get; set; }
    [Required] public Guid UserId { get; set; }
    [MaxLength(50)][Required] public required string Role { get; set; }
}
