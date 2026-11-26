using Microsoft.EntityFrameworkCore;
using iLokal.Data;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// MVC services
builder.Services.AddControllersWithViews();

var databaseUrl = builder.Configuration["DATABASE_URL"];
if (string.IsNullOrWhiteSpace(databaseUrl))
{
    throw new InvalidOperationException("Set the DATABASE_URL environment variable to a PostgreSQL connection URL.");
}

var connectionString = CreatePostgresConnectionString(databaseUrl);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

// Apply pending migrations and load sample data on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    DbSeeder.Seed(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

static string CreatePostgresConnectionString(string databaseUrl)
{
    if (!Uri.TryCreate(databaseUrl, UriKind.Absolute, out var databaseUri) ||
        (databaseUri.Scheme != "postgres" && databaseUri.Scheme != "postgresql"))
    {
        throw new InvalidOperationException("DATABASE_URL must be a PostgreSQL connection URL.");
    }

    var separator = databaseUri.UserInfo.IndexOf(':');
    var database = Uri.UnescapeDataString(databaseUri.AbsolutePath.Trim('/'));
    if (separator <= 0 || string.IsNullOrWhiteSpace(databaseUri.Host) || string.IsNullOrWhiteSpace(database))
    {
        throw new InvalidOperationException("DATABASE_URL must include a host, database, username, and password.");
    }

    return new NpgsqlConnectionStringBuilder
    {
        Host = databaseUri.Host,
        Port = databaseUri.Port > 0 ? databaseUri.Port : 5432,
        Database = database,
        Username = Uri.UnescapeDataString(databaseUri.UserInfo[..separator]),
        Password = Uri.UnescapeDataString(databaseUri.UserInfo[(separator + 1)..])
    }.ConnectionString;
}
