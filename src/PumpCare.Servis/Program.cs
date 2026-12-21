using Microsoft.EntityFrameworkCore;
using PumpCare.Podaci.Kontekst;
using PumpCare.Podaci.Repozitorijumi;
using PumpCare.PoslovnaLogika.Klase;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddDbContext<PumpCareDbContext>(opcije =>
    opcije.UseSqlServer(builder.Configuration.GetConnectionString("PumpCare")));

builder.Services.AddScoped<PumpaRepo>();
builder.Services.AddScoped<LookupRepo>();
builder.Services.AddScoped<KorisnikRepo>();
builder.Services.AddScoped<PrijavaRepo>();
builder.Services.AddScoped<PrijavaLogika>();
builder.Services.AddScoped<PumpaLogika>();
builder.Services.AddScoped<LookupLogika>();
builder.Services.AddScoped<KorisnikLogika>();
builder.Services.AddScoped<NalogRepo>();
builder.Services.AddScoped<NalogLogika>();

builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
