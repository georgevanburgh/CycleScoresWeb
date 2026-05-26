using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Azure.Identity;
using Azure.Storage.Blobs;
using CycleScoresWeb.Data;
using CycleScoresWeb.Services;
using QuestPDF.Infrastructure;
var builder = WebApplication.CreateBuilder(args);

QuestPDF.Settings.License = LicenseType.Community;

// Add services to the container.
builder.Services.AddRazorPages();
//builder.Services.AddDbContext<CycleScoresWebContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("CycleScoresWebContext") ?? throw new InvalidOperationException("Connection string 'CycleScoresWebContext' not found.")));


var connection = String.Empty;
if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddEnvironmentVariables().AddJsonFile("appsettings.Development.json");
    connection = builder.Configuration.GetConnectionString("AZURE_SQL_CONNECTIONSTRING");
}
else
{
    connection = Environment.GetEnvironmentVariable("AZURE_SQL_CONNECTIONSTRING");
}

builder.Services.AddDbContext<CycleScoresWebContext>(options =>
    options.UseSqlServer(connection));

var blobConnectionString = builder.Configuration.GetConnectionString("BlobStorage");
builder.Services.AddSingleton(_ =>
    string.IsNullOrEmpty(blobConnectionString)
        ? new BlobServiceClient(
            new Uri("https://cyclescoresweb.blob.core.windows.net"),
            new DefaultAzureCredential())
        : new BlobServiceClient(blobConnectionString));

builder.Services.AddSingleton<ICommuniqueService, CommuniqueService>();
builder.Services.AddSingleton<IPDFGeneratorService, PDFGeneratorService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<CycleScoresWebContext>();
    db.Database.Migrate();
    SeedData.Initialize(db);

    try
    {
        var blobServiceClient = scope.ServiceProvider.GetRequiredService<BlobServiceClient>();
        await BlobSeedData.InitializeAsync(blobServiceClient, app.Environment.ContentRootPath);
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning(ex, "Blob seeding skipped; is Azurite running? (docker compose up)");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
