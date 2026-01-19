// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.ComponentModel.DataAnnotations;

namespace RctDataFeed10.Api.Models.Foundations.Customers;

public partial class Customer
{
    [Required] public Guid Id { get; set; }
    [MaxLength(8)][Required] public required string AccountNumber { get; set; }
    [MaxLength(3)][Required] public required string BranchCode { get; set; }
    [MaxLength(50)][Required] public required string RegisteredName { get; set; }
    [MaxLength(50)][Required] public required string TradingAs { get; set; }
    [MaxLength(1)] public required string PriceLevel { get; set; }
    [Required] public Guid CustomerCategoryId { get; set; }
    public Guid? CompanyTypeId { get; set; }
    [MaxLength(20)][Required] public required string RegistrationNumber { get; set; }
    [MaxLength(20)] public string VatNumber { get; set; } = string.Empty;
    [MaxLength(20)] public string TvLicenceNumber { get; set; } = string.Empty;
    [Required] public Guid PaymentTerms { get; set; }
    [Required] public Guid AccountManagerId { get; set; }
    [Required] public Guid CreditControllerId { get; set; }
    [Required] public int CGILimit { get; set; }
    [Required] public int MustekLimit { get; set; }
    [MaxLength(256)] public string StatusReason { get; set; } = string.Empty;
    [MaxLength(50)] public string IntelIPINumber { get; set; } = string.Empty;
    public DateTimeOffset? DateFirstInvoice { get; set; }
    public DateTimeOffset? DateLastInvoice { get; set; }
    public DateTimeOffset? DateLastPayment { get; set; }
    [Required] public Guid TypeId { get; set; }
    [Required] public Guid StatusId { get; set; }
    [Required] public Guid Identifier { get; set; }
    [Required] public required byte[] RowGuid { get; set; }
    [Required] public Guid CreatedBy { get; set; }
    [Required] public Guid ModifiedBy { get; set; }
    [Required] public DateTimeOffset DateCreated { get; set; }
    [Required] public DateTimeOffset DateModified { get; set; }
}
