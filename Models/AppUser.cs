using System.ComponentModel.DataAnnotations;

public class AppUser
{
    public int AppUserId { get; set; }

    [Required, MaxLength(50)]
    public string Username { get; set; }

    [Required]
    public string PasswordHash { get; set; }

    public UserRole Role { get; set; } = UserRole.Profesor;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
