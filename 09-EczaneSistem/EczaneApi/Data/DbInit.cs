using Dapper;
using Microsoft.Data.SqlClient;

namespace EczaneApi.Data
{
    // Idempotent: tabloları, stored proc'ları oluşturur ve seed verisini ekler
    public static class DbInit
    {
        public static void EnsureCreated(string connectionString)
        {
            // Önce master üzerinden database'i oluştur
            var builder = new SqlConnectionStringBuilder(connectionString);
            var dbName = builder.InitialCatalog;
            builder.InitialCatalog = "master";
            using (var master = new SqlConnection(builder.ConnectionString))
            {
                master.Open();
                master.Execute($@"
                    IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = '{dbName}')
                    BEGIN
                        CREATE DATABASE [{dbName}];
                    END");
            }

            using var db = new SqlConnection(connectionString);
            db.Open();

            // ==== TABLOLAR ====
            db.Execute(@"
                IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Kullanicilar')
                BEGIN
                    CREATE TABLE Kullanicilar (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        AdSoyad NVARCHAR(120) NOT NULL,
                        Email NVARCHAR(200) NOT NULL UNIQUE,
                        Sifre NVARCHAR(200) NOT NULL
                    );
                END");

            db.Execute(@"
                IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Kategoriler')
                BEGIN
                    CREATE TABLE Kategoriler (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        Ad NVARCHAR(100) NOT NULL,
                        Aciklama NVARCHAR(400) NULL
                    );
                END");

            db.Execute(@"
                IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Ureticiler')
                BEGIN
                    CREATE TABLE Ureticiler (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        Ad NVARCHAR(120) NOT NULL,
                        Ulke NVARCHAR(60) NULL,
                        Telefon NVARCHAR(30) NULL
                    );
                END");

            db.Execute(@"
                IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Ilaclar')
                BEGIN
                    CREATE TABLE Ilaclar (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        Ad NVARCHAR(150) NOT NULL,
                        Barkod NVARCHAR(40) NULL,
                        Fiyat DECIMAL(10,2) NOT NULL,
                        StokAdedi INT NOT NULL,
                        ReceteliMi BIT NOT NULL DEFAULT 0,
                        KategoriId INT NOT NULL FOREIGN KEY REFERENCES Kategoriler(Id),
                        UreticiId INT NOT NULL FOREIGN KEY REFERENCES Ureticiler(Id)
                    );
                END");

            db.Execute(@"
                IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Musteriler')
                BEGIN
                    CREATE TABLE Musteriler (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        AdSoyad NVARCHAR(120) NOT NULL,
                        Telefon NVARCHAR(30) NULL,
                        Email NVARCHAR(150) NULL,
                        DogumTarihi DATE NOT NULL
                    );
                END");

            db.Execute(@"
                IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Satislar')
                BEGIN
                    CREATE TABLE Satislar (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        IlacId INT NOT NULL FOREIGN KEY REFERENCES Ilaclar(Id),
                        MusteriId INT NOT NULL FOREIGN KEY REFERENCES Musteriler(Id),
                        Adet INT NOT NULL,
                        ToplamTutar DECIMAL(12,2) NOT NULL,
                        SatisTarihi DATETIME NOT NULL DEFAULT GETDATE()
                    );
                END");

            // ==== STORED PROCEDURES ====
            // ---- Auth ----
            CreateOrAlter(db, "RegisterKullanici", @"
                @AdSoyad NVARCHAR(120), @Email NVARCHAR(200), @Sifre NVARCHAR(200)
                AS
                BEGIN
                    IF NOT EXISTS (SELECT 1 FROM Kullanicilar WHERE Email = @Email)
                        INSERT INTO Kullanicilar (AdSoyad, Email, Sifre) VALUES (@AdSoyad, @Email, @Sifre);
                END");

            CreateOrAlter(db, "LoginKullanici", @"
                @Email NVARCHAR(200), @Sifre NVARCHAR(200)
                AS
                BEGIN
                    SELECT Id, AdSoyad, Email, Sifre FROM Kullanicilar
                    WHERE Email = @Email AND Sifre = @Sifre;
                END");

            // ---- Kategori CRUD ----
            CreateOrAlter(db, "KategoriGetAll", @"
                AS SELECT Id, Ad, Aciklama FROM Kategoriler ORDER BY Ad");
            CreateOrAlter(db, "KategoriGetById", @"
                @Id INT AS SELECT Id, Ad, Aciklama FROM Kategoriler WHERE Id = @Id");
            CreateOrAlter(db, "KategoriAdd", @"
                @Ad NVARCHAR(100), @Aciklama NVARCHAR(400)
                AS INSERT INTO Kategoriler (Ad, Aciklama) VALUES (@Ad, @Aciklama)");
            CreateOrAlter(db, "KategoriUpdate", @"
                @Id INT, @Ad NVARCHAR(100), @Aciklama NVARCHAR(400)
                AS UPDATE Kategoriler SET Ad = @Ad, Aciklama = @Aciklama WHERE Id = @Id");
            CreateOrAlter(db, "KategoriDelete", @"
                @Id INT AS DELETE FROM Kategoriler WHERE Id = @Id");

            // ---- Uretici CRUD ----
            CreateOrAlter(db, "UreticiGetAll", @"
                AS SELECT Id, Ad, Ulke, Telefon FROM Ureticiler ORDER BY Ad");
            CreateOrAlter(db, "UreticiGetById", @"
                @Id INT AS SELECT Id, Ad, Ulke, Telefon FROM Ureticiler WHERE Id = @Id");
            CreateOrAlter(db, "UreticiAdd", @"
                @Ad NVARCHAR(120), @Ulke NVARCHAR(60), @Telefon NVARCHAR(30)
                AS INSERT INTO Ureticiler (Ad, Ulke, Telefon) VALUES (@Ad, @Ulke, @Telefon)");
            CreateOrAlter(db, "UreticiUpdate", @"
                @Id INT, @Ad NVARCHAR(120), @Ulke NVARCHAR(60), @Telefon NVARCHAR(30)
                AS UPDATE Ureticiler SET Ad = @Ad, Ulke = @Ulke, Telefon = @Telefon WHERE Id = @Id");
            CreateOrAlter(db, "UreticiDelete", @"
                @Id INT AS DELETE FROM Ureticiler WHERE Id = @Id");

            // ---- Ilac CRUD (JOIN'li) ----
            CreateOrAlter(db, "IlacGetAll", @"
                AS
                SELECT i.Id, i.Ad, i.Barkod, i.Fiyat, i.StokAdedi, i.ReceteliMi,
                       i.KategoriId, i.UreticiId,
                       k.Ad AS KategoriAd, u.Ad AS UreticiAd
                FROM Ilaclar i
                INNER JOIN Kategoriler k ON i.KategoriId = k.Id
                INNER JOIN Ureticiler u ON i.UreticiId = u.Id
                ORDER BY i.Ad");
            CreateOrAlter(db, "IlacGetById", @"
                @Id INT AS
                SELECT i.Id, i.Ad, i.Barkod, i.Fiyat, i.StokAdedi, i.ReceteliMi,
                       i.KategoriId, i.UreticiId,
                       k.Ad AS KategoriAd, u.Ad AS UreticiAd
                FROM Ilaclar i
                INNER JOIN Kategoriler k ON i.KategoriId = k.Id
                INNER JOIN Ureticiler u ON i.UreticiId = u.Id
                WHERE i.Id = @Id");
            CreateOrAlter(db, "IlacAdd", @"
                @Ad NVARCHAR(150), @Barkod NVARCHAR(40), @Fiyat DECIMAL(10,2),
                @StokAdedi INT, @ReceteliMi BIT, @KategoriId INT, @UreticiId INT
                AS INSERT INTO Ilaclar (Ad, Barkod, Fiyat, StokAdedi, ReceteliMi, KategoriId, UreticiId)
                VALUES (@Ad, @Barkod, @Fiyat, @StokAdedi, @ReceteliMi, @KategoriId, @UreticiId)");
            CreateOrAlter(db, "IlacUpdate", @"
                @Id INT, @Ad NVARCHAR(150), @Barkod NVARCHAR(40), @Fiyat DECIMAL(10,2),
                @StokAdedi INT, @ReceteliMi BIT, @KategoriId INT, @UreticiId INT
                AS UPDATE Ilaclar
                   SET Ad = @Ad, Barkod = @Barkod, Fiyat = @Fiyat, StokAdedi = @StokAdedi,
                       ReceteliMi = @ReceteliMi, KategoriId = @KategoriId, UreticiId = @UreticiId
                   WHERE Id = @Id");
            CreateOrAlter(db, "IlacDelete", @"
                @Id INT AS DELETE FROM Ilaclar WHERE Id = @Id");

            // ---- Musteri CRUD ----
            CreateOrAlter(db, "MusteriGetAll", @"
                AS SELECT Id, AdSoyad, Telefon, Email, DogumTarihi FROM Musteriler ORDER BY AdSoyad");
            CreateOrAlter(db, "MusteriGetById", @"
                @Id INT AS SELECT Id, AdSoyad, Telefon, Email, DogumTarihi FROM Musteriler WHERE Id = @Id");
            CreateOrAlter(db, "MusteriAdd", @"
                @AdSoyad NVARCHAR(120), @Telefon NVARCHAR(30), @Email NVARCHAR(150), @DogumTarihi DATE
                AS INSERT INTO Musteriler (AdSoyad, Telefon, Email, DogumTarihi)
                   VALUES (@AdSoyad, @Telefon, @Email, @DogumTarihi)");
            CreateOrAlter(db, "MusteriUpdate", @"
                @Id INT, @AdSoyad NVARCHAR(120), @Telefon NVARCHAR(30), @Email NVARCHAR(150), @DogumTarihi DATE
                AS UPDATE Musteriler SET AdSoyad = @AdSoyad, Telefon = @Telefon, Email = @Email, DogumTarihi = @DogumTarihi WHERE Id = @Id");
            CreateOrAlter(db, "MusteriDelete", @"
                @Id INT AS DELETE FROM Musteriler WHERE Id = @Id");

            // ---- Satis CRUD (JOIN'li) ----
            CreateOrAlter(db, "SatisGetAll", @"
                AS
                SELECT s.Id, s.IlacId, s.MusteriId, s.Adet, s.ToplamTutar, s.SatisTarihi,
                       i.Ad AS IlacAd, m.AdSoyad AS MusteriAd
                FROM Satislar s
                INNER JOIN Ilaclar i ON s.IlacId = i.Id
                INNER JOIN Musteriler m ON s.MusteriId = m.Id
                ORDER BY s.SatisTarihi DESC");
            CreateOrAlter(db, "SatisGetById", @"
                @Id INT AS
                SELECT s.Id, s.IlacId, s.MusteriId, s.Adet, s.ToplamTutar, s.SatisTarihi,
                       i.Ad AS IlacAd, m.AdSoyad AS MusteriAd
                FROM Satislar s
                INNER JOIN Ilaclar i ON s.IlacId = i.Id
                INNER JOIN Musteriler m ON s.MusteriId = m.Id
                WHERE s.Id = @Id");
            CreateOrAlter(db, "SatisAdd", @"
                @IlacId INT, @MusteriId INT, @Adet INT, @ToplamTutar DECIMAL(12,2), @SatisTarihi DATETIME
                AS INSERT INTO Satislar (IlacId, MusteriId, Adet, ToplamTutar, SatisTarihi)
                   VALUES (@IlacId, @MusteriId, @Adet, @ToplamTutar, @SatisTarihi)");
            CreateOrAlter(db, "SatisUpdate", @"
                @Id INT, @IlacId INT, @MusteriId INT, @Adet INT, @ToplamTutar DECIMAL(12,2), @SatisTarihi DATETIME
                AS UPDATE Satislar SET IlacId=@IlacId, MusteriId=@MusteriId, Adet=@Adet, ToplamTutar=@ToplamTutar, SatisTarihi=@SatisTarihi WHERE Id=@Id");
            CreateOrAlter(db, "SatisDelete", @"
                @Id INT AS DELETE FROM Satislar WHERE Id = @Id");

            // ==== SEED ====
            SeedData(db);
        }

        private static void CreateOrAlter(SqlConnection db, string name, string body)
        {
            db.Execute($"IF OBJECT_ID('{name}', 'P') IS NOT NULL DROP PROCEDURE {name}");
            db.Execute($"CREATE PROCEDURE {name} {body}");
        }

        private static void SeedData(SqlConnection db)
        {
            // Admin kullanıcı
            var adminExists = db.QueryFirstOrDefault<int?>(
                "SELECT Id FROM Kullanicilar WHERE Email = 'admin@test.com'");
            if (adminExists == null)
            {
                db.Execute(@"INSERT INTO Kullanicilar (AdSoyad, Email, Sifre)
                    VALUES ('Sistem Yöneticisi', 'admin@test.com', 'Admin123!')");
            }

            // Kategoriler
            if (db.QueryFirstOrDefault<int?>("SELECT TOP 1 Id FROM Kategoriler") == null)
            {
                db.Execute(@"INSERT INTO Kategoriler (Ad, Aciklama) VALUES
                    ('Antibiyotik', 'Bakteriyel enfeksiyonlara karşı kullanılan ilaçlar'),
                    ('Ağrı Kesici', 'Ağrı azaltıcı ve antipiretik ilaçlar'),
                    ('Vitamin', 'Vitamin ve mineral takviyeleri'),
                    ('Diyabet', 'Diyabet tedavisinde kullanılan ilaçlar'),
                    ('Kalp - Damar', 'Kardiyovasküler sistem ilaçları')");
            }

            // Üreticiler
            if (db.QueryFirstOrDefault<int?>("SELECT TOP 1 Id FROM Ureticiler") == null)
            {
                db.Execute(@"INSERT INTO Ureticiler (Ad, Ulke, Telefon) VALUES
                    ('Bayer', 'Almanya', '+49 214 30-1'),
                    ('Pfizer', 'ABD', '+1 212 733-2323'),
                    ('Sanofi', 'Fransa', '+33 1 53 77 40 00'),
                    ('Roche', 'İsviçre', '+41 61 688 11 11'),
                    ('Novartis', 'İsviçre', '+41 61 324 11 11')");
            }

            // İlaçlar
            if (db.QueryFirstOrDefault<int?>("SELECT TOP 1 Id FROM Ilaclar") == null)
            {
                db.Execute(@"
                    DECLARE @Ant INT = (SELECT Id FROM Kategoriler WHERE Ad = 'Antibiyotik');
                    DECLARE @Agri INT = (SELECT Id FROM Kategoriler WHERE Ad = 'Ağrı Kesici');
                    DECLARE @Vit INT = (SELECT Id FROM Kategoriler WHERE Ad = 'Vitamin');
                    DECLARE @Diy INT = (SELECT Id FROM Kategoriler WHERE Ad = 'Diyabet');
                    DECLARE @Kalp INT = (SELECT Id FROM Kategoriler WHERE Ad = 'Kalp - Damar');
                    DECLARE @Bayer INT = (SELECT Id FROM Ureticiler WHERE Ad = 'Bayer');
                    DECLARE @Pfizer INT = (SELECT Id FROM Ureticiler WHERE Ad = 'Pfizer');
                    DECLARE @Sanofi INT = (SELECT Id FROM Ureticiler WHERE Ad = 'Sanofi');
                    DECLARE @Roche INT = (SELECT Id FROM Ureticiler WHERE Ad = 'Roche');
                    DECLARE @Novartis INT = (SELECT Id FROM Ureticiler WHERE Ad = 'Novartis');

                    INSERT INTO Ilaclar (Ad, Barkod, Fiyat, StokAdedi, ReceteliMi, KategoriId, UreticiId) VALUES
                    ('Aspirin 500mg', '8699540210011', 45.50, 250, 0, @Agri, @Bayer),
                    ('Parol 500mg', '8699540210028', 32.00, 400, 0, @Agri, @Sanofi),
                    ('Augmentin 625mg', '8699540210035', 128.00, 80, 1, @Ant, @Pfizer),
                    ('Amoksilin 500mg', '8699540210042', 95.00, 120, 1, @Ant, @Novartis),
                    ('Berocca', '8699540210059', 210.00, 60, 0, @Vit, @Bayer),
                    ('Supradyn', '8699540210066', 245.00, 55, 0, @Vit, @Roche),
                    ('Glucophage 850mg', '8699540210073', 58.00, 180, 1, @Diy, @Sanofi),
                    ('Diamicron MR 60mg', '8699540210080', 84.00, 90, 1, @Diy, @Novartis),
                    ('Concor 5mg', '8699540210097', 74.00, 140, 1, @Kalp, @Bayer),
                    ('Norvasc 5mg', '8699540210103', 92.00, 100, 1, @Kalp, @Pfizer)");
            }

            // Müşteriler
            if (db.QueryFirstOrDefault<int?>("SELECT TOP 1 Id FROM Musteriler") == null)
            {
                db.Execute(@"INSERT INTO Musteriler (AdSoyad, Telefon, Email, DogumTarihi) VALUES
                    ('Ayşe Yılmaz', '05321112233', 'ayse.yilmaz@mail.com', '1985-03-14'),
                    ('Mehmet Demir', '05334455667', 'mehmet.demir@mail.com', '1972-11-02'),
                    ('Zeynep Kaya', '05457788990', 'zeynep.kaya@mail.com', '1990-06-25'),
                    ('Can Arslan', '05561122334', 'can.arslan@mail.com', '1968-08-10'),
                    ('Elif Öztürk', '05663344556', 'elif.ozturk@mail.com', '1995-02-19'),
                    ('Deniz Şahin', '05772211888', 'deniz.sahin@mail.com', '1978-09-30')");
            }

            // Satışlar
            if (db.QueryFirstOrDefault<int?>("SELECT TOP 1 Id FROM Satislar") == null)
            {
                db.Execute(@"
                    DECLARE @Aspirin INT = (SELECT Id FROM Ilaclar WHERE Ad = 'Aspirin 500mg');
                    DECLARE @Parol INT = (SELECT Id FROM Ilaclar WHERE Ad = 'Parol 500mg');
                    DECLARE @Berocca INT = (SELECT Id FROM Ilaclar WHERE Ad = 'Berocca');
                    DECLARE @Glucophage INT = (SELECT Id FROM Ilaclar WHERE Ad = 'Glucophage 850mg');
                    DECLARE @Concor INT = (SELECT Id FROM Ilaclar WHERE Ad = 'Concor 5mg');
                    DECLARE @Augmentin INT = (SELECT Id FROM Ilaclar WHERE Ad = 'Augmentin 625mg');
                    DECLARE @Ayse INT = (SELECT Id FROM Musteriler WHERE AdSoyad = 'Ayşe Yılmaz');
                    DECLARE @Mehmet INT = (SELECT Id FROM Musteriler WHERE AdSoyad = 'Mehmet Demir');
                    DECLARE @Zeynep INT = (SELECT Id FROM Musteriler WHERE AdSoyad = 'Zeynep Kaya');
                    DECLARE @Can INT = (SELECT Id FROM Musteriler WHERE AdSoyad = 'Can Arslan');
                    DECLARE @Elif INT = (SELECT Id FROM Musteriler WHERE AdSoyad = 'Elif Öztürk');

                    INSERT INTO Satislar (IlacId, MusteriId, Adet, ToplamTutar, SatisTarihi) VALUES
                    (@Aspirin, @Ayse, 2, 91.00, '2026-05-10'),
                    (@Parol, @Mehmet, 1, 32.00, '2026-05-11'),
                    (@Berocca, @Zeynep, 1, 210.00, '2026-05-15'),
                    (@Glucophage, @Can, 3, 174.00, '2026-05-20'),
                    (@Concor, @Can, 2, 148.00, '2026-05-20'),
                    (@Augmentin, @Elif, 1, 128.00, '2026-05-25'),
                    (@Aspirin, @Zeynep, 1, 45.50, '2026-06-01'),
                    (@Parol, @Ayse, 2, 64.00, '2026-06-08')");
            }
        }
    }
}
