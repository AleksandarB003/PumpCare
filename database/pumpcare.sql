-- PumpCare - baza podataka

IF DB_ID(N'PumpCare') IS NULL
    CREATE DATABASE PumpCare;
GO

USE PumpCare;
GO

DROP TABLE IF EXISTS dbo.StavkaNaloga;
DROP TABLE IF EXISTS dbo.RadniNalog;
DROP TABLE IF EXISTS dbo.Prijava;
DROP TABLE IF EXISTS dbo.Pumpa;
DROP TABLE IF EXISTS dbo.Korisnik;
DROP TABLE IF EXISTS dbo.StatusNaloga;
DROP TABLE IF EXISTS dbo.StatusPrijave;
DROP TABLE IF EXISTS dbo.TipKvara;
DROP TABLE IF EXISTS dbo.Prioritet;
DROP TABLE IF EXISTS dbo.Hitnost;
DROP TABLE IF EXISTS dbo.Uloga;
GO

CREATE TABLE dbo.Uloga (
    Id int PRIMARY KEY,
    Naziv nvarchar(30) NOT NULL UNIQUE
);

CREATE TABLE dbo.Hitnost (
    Id int PRIMARY KEY,
    Naziv nvarchar(30) NOT NULL UNIQUE
);

CREATE TABLE dbo.Prioritet (
    Id int PRIMARY KEY,
    Naziv nvarchar(30) NOT NULL UNIQUE
);

CREATE TABLE dbo.TipKvara (
    Id int PRIMARY KEY,
    Naziv nvarchar(50) NOT NULL UNIQUE
);

CREATE TABLE dbo.StatusPrijave (
    Id int PRIMARY KEY,
    Naziv nvarchar(30) NOT NULL UNIQUE
);

CREATE TABLE dbo.StatusNaloga (
    Id int PRIMARY KEY,
    Naziv nvarchar(30) NOT NULL UNIQUE
);
GO

CREATE TABLE dbo.Korisnik (
    Id int IDENTITY(1,1) PRIMARY KEY,
    KorisnickoIme nvarchar(50) NOT NULL UNIQUE,
    LozinkaHash nvarchar(100) NOT NULL,
    Ime nvarchar(30) NOT NULL,
    Prezime nvarchar(30) NOT NULL,
    UlogaId int NOT NULL REFERENCES dbo.Uloga (Id),
    Aktivan bit NOT NULL DEFAULT 1
);

CREATE TABLE dbo.Pumpa (
    Id int IDENTITY(1,1) PRIMARY KEY,
    Sifra nvarchar(20) NOT NULL UNIQUE,
    Naziv nvarchar(100) NOT NULL,
    Lokacija nvarchar(100) NOT NULL,
    Tip nvarchar(50) NULL
);

CREATE TABLE dbo.Prijava (
    Id int IDENTITY(1,1) PRIMARY KEY,
    PumpaId int NOT NULL REFERENCES dbo.Pumpa (Id),
    TehnicarId int NOT NULL REFERENCES dbo.Korisnik (Id),
    TipKvaraId int NOT NULL REFERENCES dbo.TipKvara (Id),
    HitnostId int NOT NULL REFERENCES dbo.Hitnost (Id),
    Opis nvarchar(500) NOT NULL,
    VremePrijave datetime2(0) NOT NULL DEFAULT SYSDATETIME(),
    StatusPrijaveId int NOT NULL DEFAULT 1 REFERENCES dbo.StatusPrijave (Id)
);

CREATE TABLE dbo.RadniNalog (
    Id int IDENTITY(1,1) PRIMARY KEY,
    PrijavaId int NOT NULL UNIQUE REFERENCES dbo.Prijava (Id),
    KreiraoId int NOT NULL REFERENCES dbo.Korisnik (Id),
    DodeljeniTehnicarId int NOT NULL REFERENCES dbo.Korisnik (Id),
    PrioritetId int NOT NULL REFERENCES dbo.Prioritet (Id),
    StatusNalogaId int NOT NULL DEFAULT 1 REFERENCES dbo.StatusNaloga (Id),
    DatumKreiranja datetime2(0) NOT NULL DEFAULT SYSDATETIME(),
    Rok date NULL,
    DatumZavrsetka datetime2(0) NULL,
    Napomena nvarchar(500) NULL,
    CHECK (DatumZavrsetka IS NULL OR DatumZavrsetka >= DatumKreiranja)
);

CREATE TABLE dbo.StavkaNaloga (
    Id int IDENTITY(1,1) PRIMARY KEY,
    RadniNalogId int NOT NULL REFERENCES dbo.RadniNalog (Id) ON DELETE CASCADE,
    OpisPosla nvarchar(200) NOT NULL,
    UtrosenDeo nvarchar(100) NULL,
    Kolicina int NOT NULL DEFAULT 0 CHECK (Kolicina >= 0)
);
GO

CREATE INDEX IX_Prijava_Status ON dbo.Prijava (StatusPrijaveId, VremePrijave DESC);
CREATE INDEX IX_Prijava_Pumpa ON dbo.Prijava (PumpaId);
CREATE INDEX IX_Nalog_Tehnicar ON dbo.RadniNalog (DodeljeniTehnicarId, StatusNalogaId);
CREATE INDEX IX_Stavka_Nalog ON dbo.StavkaNaloga (RadniNalogId);
GO

INSERT INTO dbo.Uloga (Id, Naziv) VALUES
    (1, N'Tehničar'),
    (2, N'Odgovorno lice');

INSERT INTO dbo.Hitnost (Id, Naziv) VALUES
    (1, N'Niska'),
    (2, N'Srednja'),
    (3, N'Visoka'),
    (4, N'Kritična');

INSERT INTO dbo.Prioritet (Id, Naziv) VALUES
    (1, N'Nizak'),
    (2, N'Srednji'),
    (3, N'Visok'),
    (4, N'Kritičan');

INSERT INTO dbo.TipKvara (Id, Naziv) VALUES
    (1, N'Curenje'),
    (2, N'Pregrevanje'),
    (3, N'Vibracije'),
    (4, N'Neuobičajena buka'),
    (5, N'Pad pritiska'),
    (6, N'Električni kvar'),
    (7, N'Ostalo');

INSERT INTO dbo.StatusPrijave (Id, Naziv) VALUES
    (1, N'Prijavljena'),
    (2, N'U obradi'),
    (3, N'Nalog kreiran'),
    (4, N'U toku'),
    (5, N'Završena'),
    (6, N'Odbačena');

INSERT INTO dbo.StatusNaloga (Id, Naziv) VALUES
    (1, N'Kreiran'),
    (2, N'U toku'),
    (3, N'Završen'),
    (4, N'Otkazan');
GO

INSERT INTO dbo.Korisnik (KorisnickoIme, LozinkaHash, Ime, Prezime, UlogaId) VALUES
    (N'odgovorno.lice', N'$2b$11$wUYQPIealmSwBxk9B37fEeGAeLd1azd7XK7vz1oVtAY6Ycyfh52cO', N'Marija', N'Petrović', 2),
    (N'tehnicar1', N'$2b$11$wUYQPIealmSwBxk9B37fEeGAeLd1azd7XK7vz1oVtAY6Ycyfh52cO', N'Nikola', N'Jovanović', 1),
    (N'tehnicar2', N'$2b$11$wUYQPIealmSwBxk9B37fEeGAeLd1azd7XK7vz1oVtAY6Ycyfh52cO', N'Stefan', N'Marković', 1),
    (N'tehnicar3', N'$2b$11$wUYQPIealmSwBxk9B37fEeGAeLd1azd7XK7vz1oVtAY6Ycyfh52cO', N'Ivana', N'Ilić', 1);

INSERT INTO dbo.Pumpa (Sifra, Naziv, Lokacija, Tip) VALUES
    (N'P-001', N'Glavna napojna pumpa', N'Postrojenje A, hala 1', N'Centrifugalna'),
    (N'P-002', N'Rashladna pumpa 1', N'Postrojenje A, hala 2', N'Centrifugalna'),
    (N'P-003', N'Rashladna pumpa 2', N'Postrojenje A, hala 2', N'Centrifugalna'),
    (N'P-004', N'Pumpa za doziranje hemikalija', N'Postrojenje B, hala 1', N'Klipna'),
    (N'P-005', N'Drenažna pumpa', N'Postrojenje B, podrum', N'Potopna'),
    (N'P-006', N'Vatrogasna pumpa', N'Spoljno skladište', N'Centrifugalna');

INSERT INTO dbo.Prijava (PumpaId, TehnicarId, TipKvaraId, HitnostId, Opis, VremePrijave, StatusPrijaveId) VALUES
    (1, 2, 1, 3, N'Curi zaptivka na izlaznoj strani, vidljiva lokva ulja.', DATEADD(DAY, -3, SYSDATETIME()), 3),
    (2, 3, 3, 2, N'Pojačane vibracije pri radu na punom opterećenju.', DATEADD(DAY, -2, SYSDATETIME()), 1),
    (4, 2, 5, 4, N'Nagli pad pritiska, pumpa je isključena iz procesa.', DATEADD(DAY, -1, SYSDATETIME()), 1),
    (5, 4, 4, 1, N'Povremena neuobičajena buka, pumpa radi normalno.', SYSDATETIME(), 1);

INSERT INTO dbo.RadniNalog (PrijavaId, KreiraoId, DodeljeniTehnicarId, PrioritetId, StatusNalogaId, Rok, Napomena) VALUES
    (1, 1, 3, 3, 1, CAST(DATEADD(DAY, 2, SYSDATETIME()) AS date), N'Zameniti zaptivku i proveriti nivo ulja.');

INSERT INTO dbo.StavkaNaloga (RadniNalogId, OpisPosla, UtrosenDeo, Kolicina) VALUES
    (1, N'Demontaža i zamena zaptivke', N'Mehanička zaptivka MZ-40', 1),
    (1, N'Dopuna ulja', N'Ulje ISO VG 46 (litara)', 2);
GO
