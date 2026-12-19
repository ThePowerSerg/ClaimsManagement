namespace ClaimsManagementFunctions.Models;

public class Claim
{
    public int Id { get; set; }

    public string ClaimantName { get; set; } = "";

    public string Description { get; set; } = "";

    public decimal Amount { get; set; }

    public string Status { get; set; } = "Pending";

    public DateTime CreatedDate { get; set; }
        = DateTime.UtcNow;
}