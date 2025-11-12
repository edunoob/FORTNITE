using System;

public class Profile
{
    public string Username { get; set; }
    public string DisplayName { get; set; }
    public string Email { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool ReceiveNewsletter { get; set; }
    public string AvatarPath { get; set; }
    public string PasswordHash { get; set; } // Cambiar de StringComparison a string
}