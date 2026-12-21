using Microsoft.AspNetCore.Authentication.Cookies;
using PumpCare.Web.Servisi;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddHttpClient<PumpCareKlijent>(klijent =>
{
    klijent.BaseAddress = new Uri(builder.Configuration["Servis:BaseUrl"]!);
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opcije =>
    {
        opcije.LoginPath = "/Pristup/Login";
        opcije.AccessDeniedPath = "/Pristup/Login";
        opcije.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Prijave}/{action=Index}/{id?}");

app.Run();
