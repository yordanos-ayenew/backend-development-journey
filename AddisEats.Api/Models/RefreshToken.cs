namespace AddisEats.Api.Models;

public class RefreshToken
{
    public string Token { get; set; } = "";
    public int UserId { get; set; }
    public DateTime ExpiresUtc { get; set; }
    public DateTime? RevokedUtc { get; set; }
    public string? ReplacedBy { get; set; }

    public bool IsActive =>
        RevokedUtc is null && DateTime.UtcNow < ExpiresUtc;
}