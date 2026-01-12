using PalamutKartvizit.Repository;
using PalamutKartvizit.Services;
using Microsoft.Data.SqlClient;  
using System.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IDbConnection>(sp =>
    new SqlConnection(builder.Configuration.GetConnectionString("DefaultConnection")));

//Repositories
builder.Services.AddScoped<IKartvizitRepository, KartvizitRepository>();

//Services
builder.Services.AddScoped<IKartvizitService, KartvizitService>();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Kartvizit}/{action=Index}/{id?}")
//    .WithStaticAssets();

app.MapControllerRoute(
    name: "kartvizit_detay",
    pattern: "Kartvizit/{id:guid}",
    defaults: new { controller = "Kartvizit", action = "Index" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Kartvizit}/{action=Index}/{id?}");

app.Run();
