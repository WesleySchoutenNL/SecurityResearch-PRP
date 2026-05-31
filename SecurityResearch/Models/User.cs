using System.ComponentModel.DataAnnotations;

namespace SecurityResearch.Models;

public class User
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Username is verplicht")]
    [StringLength(50, MinimumLength = 3)]
    public string Username { get; set; }

    [Required(ErrorMessage = "Wachtwoord is verplicht")]
    [StringLength(255, MinimumLength = 8)]
    public string Password { get; set; }

    [Required]
    [EmailAddress(ErrorMessage = "Ongeldig email adres")]
    public string Email { get; set; }
}