using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace CvSite.Data.Entities;

/// <summary>
/// En användare av CV-siten. Ärver från IdentityUser, som redan innehåller
/// e-post, telefonnummer, användarnamn och lösenordshash.
/// </summary>
public class ApplicationUser : IdentityUser
{
    [Required(ErrorMessage = "Förnamn måste anges.")]
    [StringLength(50, ErrorMessage = "Förnamnet får vara högst {1} tecken.")]
    [Display(Name = "Förnamn")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Efternamn måste anges.")]
    [StringLength(50, ErrorMessage = "Efternamnet får vara högst {1} tecken.")]
    [Display(Name = "Efternamn")]
    public string LastName { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "Adressen får vara högst {1} tecken.")]
    [Display(Name = "Adress")]
    public string? Address { get; set; }

    /// <summary>Privat profil syns bara för inloggade användare (G-krav 6).</summary>
    [Display(Name = "Privat profil")]
    public bool IsPrivate { get; set; }

    /// <summary>
    /// False när användaren har avslutat sitt konto. Kontot tas aldrig bort,
    /// men ska då inte synas någonstans på sidan (VG-krav 3).
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Relativ sökväg till profilbilden under wwwroot, t.ex. "/uploads/profiles/abc.jpg".</summary>
    [StringLength(260)]
    public string? ProfileImagePath { get; set; }

    /// <summary>Antal besök på användarens CV-sida (VG-krav 1–2).</summary>
    public int ProfileViews { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>Hela namnet, används för visning. Sparas inte i databasen.</summary>
    public string FullName => $"{FirstName} {LastName}";

    // Navigeringsegenskaper
    public Cv? Cv { get; set; }
    public ICollection<Project> CreatedProjects { get; set; } = new List<Project>();
    public ICollection<UserProject> ProjectMemberships { get; set; } = new List<UserProject>();
    public ICollection<Message> ReceivedMessages { get; set; } = new List<Message>();
    public ICollection<Message> SentMessages { get; set; } = new List<Message>();
}
