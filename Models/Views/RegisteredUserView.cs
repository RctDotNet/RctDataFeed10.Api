namespace RctDataFeed10.Api.Models.Views;

public class RegisteredUserView
{
    public Guid ID { get; set; }
    public required string AccountNumber { get; set; }
    public required string RegisteredName { get; set; }
    public required string Branch { get; set; }
    public required string Level { get; set; }
    public required string Contact { get; set; }
    public required string Email { get; set; }
    public required string Mobile { get; set; }
    public required string Status { get; set; }
    public required string CreatedBy { get; set; }
    public required string ModifiedBy { get; set; }
    public DateTime DateCreated { get; set; }
    public DateTime DateModified { get; set; }
    public bool? IsAll { get; set; }
    public bool? IsJHB { get; set; }
    public bool? IsCPT { get; set; }
    public bool? IsDBN { get; set; }
    public bool? IsPLZ { get; set; }
    public bool? IsBLM { get; set; }
}
