# PumpCare

Sistem za upravljanje industrijskim pumpama. Seminarski rad iz predmeta Internet tehnologije.

Student: Aleksandar Bilbija, MIT 19/26
Profesorka: Ljubica Kazi

## Opis

Aplikacija povezuje dva procesa održavanja pumpi.

Prvi je prijava kvara. Tehničar na terenu u mobilnoj aplikaciji izabere pumpu, tip kvara i hitnost, upiše opis i pošalje prijavu. Mobilna aplikacija poziva REST servis, a servis prijavu upisuje u bazu na serveru.

Drugi je obrada prijave. Odgovorno lice u web aplikaciji vidi prijave koje su stigle, određuje prioritet, pravi radni nalog sa stavkama i dodeljuje ga tehničaru. Prijava dobija novi status čim se za nju napravi nalog.

Podaci idu u jednom smeru, od mobilne aplikacije ka web aplikaciji, preko baze. Mobilna aplikacija radi samo uz internet vezu.

## Tehnologije

.NET 8, ASP.NET Core Web API, ASP.NET Core MVC, .NET MAUI (Android), Entity Framework Core, SQL Server.

## Struktura

```
PumpCare.sln
database/pumpcare.sql
src/
  PumpCare.Podaci           modeli, DbContext, repozitorijumi
  PumpCare.PoslovnaLogika   pravila i provere
  PumpCare.Dto              klase koje servis prima i vraća
  PumpCare.Servis           REST servis
  PumpCare.Web              web aplikacija
  PumpCare.Mobile           mobilna aplikacija
```

Web i mobilna aplikacija ne pristupaju bazi, već samo pozivaju servis.

## Baza

Skripta `database/pumpcare.sql` pravi bazu PumpCare sa tabelama Korisnik, Pumpa, Prijava, RadniNalog i StavkaNaloga, kao i lookup tabelama (uloga, hitnost, prioritet, tip kvara, status prijave, status naloga). Ubacuje i test podatke: 4 korisnika, 6 pumpi, 4 prijave i jedan radni nalog.

Lozinke se čuvaju kao BCrypt heš. Skripta pri pokretanju briše postojeće tabele, pa se podaci gube.

## Pokretanje

1. U SQL Server Management Studiju pokrenuti `database/pumpcare.sql`.
2. U projektu `PumpCare.Servis` napraviti fajl `appsettings.Development.json` sa svojim connection stringom:

```json
{
  "ConnectionStrings": {
    "PumpCare": "Server=localhost\\SQLEXPRESS;Database=PumpCare;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

3. Otvoriti `PumpCare.sln` u Visual Studiju, postaviti `PumpCare.Servis` kao startup projekat i pokrenuti ga. Servis se testira preko Swagger stranice.

## REST servis

| Metoda | Ruta | Opis |
|---|---|---|
| GET | `/api/prijave` | lista prijava, najnovija prva (opciono `?statusId=1`) |
| GET | `/api/prijave/{id}` | jedna prijava |
| POST | `/api/prijave` | nova prijava kvara |

Pri upisu nove prijave proverava se da je opis unet (najviše 500 karaktera), da tip kvara, hitnost i pumpa postoje i da je korisnik aktivan tehničar. Nova prijava dobija status Prijavljena.

Primer tela zahteva za `POST /api/prijave`:

```json
{
  "pumpaId": 1,
  "tehnicarId": 2,
  "tipKvaraId": 1,
  "hitnostId": 2,
  "opis": "Curi zaptivka na izlaznoj strani."
}
```
