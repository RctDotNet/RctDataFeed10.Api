// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.ComponentModel.DataAnnotations;

namespace RctDataFeed10.Api.Models.Foundations.People;

public partial class Person
{
    [Required] public Guid Id { get; set; }
    [MaxLength(3)][Required] public required string Branch { get; set; }
    [MaxLength(50)][Required] public required string UserName { get; set; }
    [MaxLength(50)][Required] public required string EmployeeId { get; set; }
    [MaxLength(50)] public string? EmployeeNumber { get; set; }
    [MaxLength(128)][Required] public required string Email { get; set; }
    [MaxLength(50)][Required] public required string FirstName { get; set; }
    [MaxLength(50)] public string? MiddleName { get; set; }
    [MaxLength(50)][Required] public required string LastName { get; set; }
    [MaxLength(50)] public string? Title { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public DateOnly? DateStarted { get; set; }
    public DateOnly? DateEnded { get; set; }
    [MaxLength(50)] public string? Salutation { get; set; }
    public Guid? DepartmentId { get; set; }
    public Guid? JobTitleId { get; set; }
    public Guid? TypeId { get; set; }
    public Guid? StatusId { get; set; }
    [Required] public Guid Identifier { get; set; }
    [Required] public required byte[] RowGuid { get; set; }
    public Guid? CreatedBy { get; set; }
    public Guid? ModifiedBy { get; set; }
    [Required] public DateTimeOffset DateCreated { get; set; }
    [Required] public DateTimeOffset DateModified { get; set; }
    [MaxLength(500)] public string? Password { get; set; }
}
