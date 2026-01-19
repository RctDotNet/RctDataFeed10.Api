// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.ComponentModel.DataAnnotations;

namespace RctDataFeed10.Api.Models.Foundations.CustomerBalances;

public partial class CustomerBalance
{
    [Required] public Guid Id { get; set; }
    [MaxLength(8)][Required] public required string AccountNumber { get; set; }
    [Required] public DateOnly ReportDate { get; set; }
    [Required] public decimal VirtualBalance { get; set; }
    [Required] public decimal TrueBalance { get; set; }
    [Required] public decimal Current { get; set; }
    [Required] public decimal Days030 { get; set; }
    [Required] public decimal Days060 { get; set; }
    [Required] public decimal Days090 { get; set; }
    [Required] public decimal Days090Plus { get; set; }
    [Required] public decimal OverPay { get; set; }
    [Required] public decimal TotalDue { get; set; }
}
