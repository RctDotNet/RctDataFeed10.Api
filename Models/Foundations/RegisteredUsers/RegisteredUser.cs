// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.ComponentModel.DataAnnotations;

namespace RctDataFeed10.Api.Models.Foundations.RegisteredUsers;

public partial class RegisteredUser
{
    [Required] public Guid ID { get; set; }
    [MaxLength(8)][Required] public string AccountNumber { get; set; } = string.Empty;
    [MaxLength(3)][Required] public string Branch { get; set; } = string.Empty;
    [MaxLength(1)][Required] public string Level { get; set; } = string.Empty;
    [MaxLength(50)][Required] public string Contact { get; set; } = string.Empty;
    [MaxLength(50)][Required] public string Email { get; set; } = string.Empty;
    [MaxLength(50)][Required] public string Mobile { get; set; } = string.Empty;
    [MaxLength(50)][Required] public string Status { get; set; } = string.Empty;
    [MaxLength(50)] public string CreatedBy { get; set; } = string.Empty;
    [MaxLength(50)] public string ModifiedBy { get; set; } = string.Empty;
    public DateTime DateCreated { get; set; } = DateTime.Now;
    public DateTime DateModified { get; set; } = DateTime.Now;
    public bool IsAll { get; set; } = false;
    public bool IsJHB { get; set; } = false;
    public bool IsCPT { get; set; } = false;
    public bool IsDBN { get; set; } = false;
    public bool IsPLZ { get; set; } = false;
    public bool IsBLM { get; set; } = false;
}
