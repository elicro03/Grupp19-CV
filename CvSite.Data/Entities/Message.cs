using System.ComponentModel.DataAnnotations;

namespace CvSite.Data.Entities;

/// <summary>
/// Ett meddelande som skickats till en användare från dennes CV-sida.
/// Avsändaren kan vara inloggad (SenderId sätts) eller anonym (bara SenderName).
/// </summary>
public class Message
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Meddelandet får inte vara tomt.")]
    [StringLength(2000, ErrorMessage = "Meddelandet får vara högst {1} tecken.")]
    [Display(Name = "Meddelande")]
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Avsändarens namn. För inloggade sätts det automatiskt från profilen,
    /// för anonyma måste det skrivas in (G-krav 11a).
    /// </summary>
    [Required(ErrorMessage = "Du måste ange ditt namn.")]
    [StringLength(100, ErrorMessage = "Namnet får vara högst {1} tecken.")]
    [Display(Name = "Ditt namn")]
    public string SenderName { get; set; } = string.Empty;

    public DateTime SentAt { get; set; } = DateTime.Now;

    [Display(Name = "Läst")]
    public bool IsRead { get; set; }

    /// <summary>Null om meddelandet skickades av en anonym besökare.</summary>
    public string? SenderId { get; set; }
    public ApplicationUser? Sender { get; set; }

    [Required]
    public string ReceiverId { get; set; } = string.Empty;
    public ApplicationUser Receiver { get; set; } = null!;
}
