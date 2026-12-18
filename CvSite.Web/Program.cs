using CvSite.Data;
using CvSite.Data.Entities;
using CvSite.Data.Seed;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// |DataDirectory| i connection string pekar på mappen App_Data i webbprojektet.
// Det gör att databasfilen (CvSite.mdf) följer med projektet och att appen
// fungerar på alla datorer utan att man ändrar någon sökväg.
var dataDirectory = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
Directory.CreateDirectory(dataDirectory);
AppDomain.CurrentDomain.SetData("DataDirectory", dataDirectory);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' saknas i appsettings.json.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// ASP.NET Core Identity med vår egen användarklass.
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 6;
        options.Password.RequireNonAlphanumeric = false;
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Vart användaren skickas om de inte är inloggade eller saknar behörighet.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Skapa/uppdatera databasen och lägg in testdata vid start.
await InitializeDatabaseAsync(app);

if (app.Environment.IsDevelopment())
{
    // Visar detaljerade fel för oss utvecklare.
    app.UseDeveloperExceptionPage();
}
else
{
    // Visar en vänlig felsida för användare.
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Visar en egen sida för t.ex. 404 (sidan finns inte) och 403 (ingen behörighet).
app.UseStatusCodePagesWithReExecute("/Home/StatusCode/{0}");

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

/// <summary>Kör väntande migreringar och fyller en tom databas med testdata.</summary>
static async Task InitializeDatabaseAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();

    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync();

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        await DbSeeder.SeedAsync(context, userManager);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Det gick inte att skapa eller fylla databasen. Kontrollera connection string och att SQL Server Express (LocalDB) är installerat.");
        throw;
    }
}
