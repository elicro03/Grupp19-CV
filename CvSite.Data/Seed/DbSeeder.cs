using CvSite.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CvSite.Data.Seed;

/// <summary>
/// Fyller en tom databas med testdata så att alla i gruppen har samma
/// användare, CV:n och projekt att testa mot.
/// Alla testanvändare har lösenordet <see cref="TestPassword"/>.
/// </summary>
public static class DbSeeder
{
    public const string TestPassword = "Test123!";

    public static async Task SeedAsync(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        // Kör bara om databasen saknar användare, så att egna ändringar inte skrivs över.
        if (await context.Users.AnyAsync())
        {
            return;
        }

        var anna = await CreateUserAsync(userManager, "anna@test.se", "Anna", "Andersson", "Storgatan 1, Örebro", isPrivate: false);
        var erik = await CreateUserAsync(userManager, "erik@test.se", "Erik", "Eriksson", "Drottninggatan 5, Örebro", isPrivate: false);
        var sara = await CreateUserAsync(userManager, "sara@test.se", "Sara", "Svensson", null, isPrivate: true);
        var nils = await CreateUserAsync(userManager, "nils@test.se", "Nils", "Nilsson", "Kungsgatan 12, Stockholm", isPrivate: false);

        context.Cvs.AddRange(
            new Cv
            {
                UserId = anna.Id,
                Summary = "Systemvetare med intresse för webbutveckling och databaser.",
                Skills = { new Skill { Name = "ASP.NET" }, new Skill { Name = "C#" }, new Skill { Name = "SQL" } },
                Educations = { new Education { School = "Örebro universitet", Program = "Systemvetenskap", StartYear = 2024 } },
                Experiences = { new Experience { Employer = "ICA", Role = "Kassör", StartDate = new DateTime(2021, 6, 1), EndDate = new DateTime(2024, 8, 31) } }
            },
            new Cv
            {
                UserId = erik.Id,
                Summary = "Fullstackutvecklare som gillar frontend.",
                Skills = { new Skill { Name = "Fullstack" }, new Skill { Name = "JavaScript" }, new Skill { Name = "C#" } },
                Educations = { new Education { School = "Örebro universitet", Program = "Informatik", StartYear = 2023 } },
                Experiences = { new Experience { Employer = "Webbyrån AB", Role = "Praktikant", Description = "Byggde webbplatser i ASP.NET.", StartDate = new DateTime(2025, 6, 1), EndDate = new DateTime(2025, 8, 15) } }
            },
            new Cv
            {
                UserId = sara.Id,
                Summary = "Har en privat profil, syns bara för inloggade.",
                Skills = { new Skill { Name = "Python" }, new Skill { Name = "SQL" } },
                Educations = { new Education { School = "Uppsala universitet", Program = "Datavetenskap", StartYear = 2022, EndYear = 2025 } }
            },
            new Cv
            {
                UserId = nils.Id,
                Summary = "Projektledare med teknisk bakgrund.",
                Skills = { new Skill { Name = "Projektledning" }, new Skill { Name = "ASP.NET" } },
                Experiences = { new Experience { Employer = "Konsultbolaget", Role = "Projektledare", StartDate = new DateTime(2022, 1, 1) } }
            });

        var cvSite = new Project
        {
            Title = "CV-siten",
            Description = "Webbplats för att visa CV:n och projekt, byggd i ASP.NET Core MVC.",
            CreatorId = anna.Id,
            CreatedAt = DateTime.Now.AddDays(-10)
        };
        cvSite.Members.Add(new UserProject { UserId = anna.Id });
        cvSite.Members.Add(new UserProject { UserId = erik.Id });
        cvSite.Members.Add(new UserProject { UserId = sara.Id });

        var bookingApp = new Project
        {
            Title = "Bokningsappen",
            Description = "App för att boka grupprum på campus.",
            CreatorId = nils.Id,
            CreatedAt = DateTime.Now.AddDays(-2)
        };
        bookingApp.Members.Add(new UserProject { UserId = nils.Id });
        bookingApp.Members.Add(new UserProject { UserId = anna.Id });

        context.Projects.AddRange(cvSite, bookingApp);

        context.Messages.AddRange(
            new Message { ReceiverId = anna.Id, SenderId = erik.Id, SenderName = erik.FullName, Content = "Hej Anna! Vill du vara med i ett nytt projekt?" },
            new Message { ReceiverId = anna.Id, SenderName = "Rekryterare Robin", Content = "Hej! Vi söker en .NET-utvecklare, hör av dig.", SentAt = DateTime.Now.AddDays(-1) });

        await context.SaveChangesAsync();
    }

    private static async Task<ApplicationUser> CreateUserAsync(
        UserManager<ApplicationUser> userManager, string email, string firstName, string lastName, string? address, bool isPrivate)
    {
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FirstName = firstName,
            LastName = lastName,
            Address = address,
            IsPrivate = isPrivate
        };

        var result = await userManager.CreateAsync(user, TestPassword);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Kunde inte skapa testanvändaren {email}: {errors}");
        }

        return user;
    }
}
