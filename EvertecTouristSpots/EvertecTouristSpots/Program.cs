using EvertecTouristSpots.Components;
using EvertecTouristSpots.Data;
using EvertecTouristSpots.Shared.Mappings;
using EvertecTouristSpots.Shared.Request;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;
using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMudServices();

builder.Services.AddHttpClient();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://localhost:7156")
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.EnsureCreated();
}


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(EvertecTouristSpots.Client._Imports).Assembly);


app.MapGet("/api/tourist-spots", async (AppDbContext context) =>
{
    var touristSpots = await context.TouristSpots
        .OrderByDescending(x => x.CreatedAt).ToListAsync();

    var touristSpotsResponse = touristSpots.Select(x => x.ToResponse()).ToList();

    return Results.Ok(touristSpotsResponse);
});

app.MapPost("/api/tourist-spots", async (CreateTouristSpotRequest request, AppDbContext context) =>
{
    var validationResults = new List<ValidationResult>();
    var validationContext = new ValidationContext(request);

    if (!Validator.TryValidateObject(request, validationContext, validationResults, true))
    {
        return Results.BadRequest(validationResults.Select(v => v.ErrorMessage));
    }

    var touristSpot = request.ToEntity();

    context.TouristSpots.Add(touristSpot);
    await context.SaveChangesAsync();

    var touristSpotResponse = touristSpot.ToResponse();

    return Results.Created($"/api/tourist-spots/{touristSpot.Id}", touristSpotResponse);
});

app.Run();
