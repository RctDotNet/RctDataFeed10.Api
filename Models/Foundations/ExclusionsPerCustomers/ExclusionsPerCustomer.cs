// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.ComponentModel.DataAnnotations;

namespace RctDataFeed10.Api.Models.Foundations.ExclusionsPerCustomers;

public partial class ExclusionsPerCustomer
{
    [Required] public int Id { get; set; }
    [MaxLength(8)][Required] public string AccountNumber { get; set; } = string.Empty;
    [MaxLength(50)][Required] public string ProductLine { get; set; } = string.Empty;
}
