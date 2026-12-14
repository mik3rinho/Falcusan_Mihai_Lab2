using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Falcusan_Mihai_Lab2.Data;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddDbContext<Falcusan_Mihai_Lab2Context>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Falcusan_Mihai_Lab2Context") ?? throw new InvalidOperationException("Connection string 'Falcusan_Mihai_Lab2Context' not found.")));

var app = builder.Build();

// aplica automat migrarile la pornire (creeaza/actualizeaza baza de date SQLite)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<Falcusan_Mihai_Lab2Context>();
    db.Database.Migrate();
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
