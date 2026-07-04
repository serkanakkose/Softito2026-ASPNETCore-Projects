using ProjectCodeFirst.Models;

namespace ProjectCodeFirst.Data;

public static class DbSeeder
{
    public static void Seed(ArtGalleryDbContext ctx)
    {
        if (ctx.Categories.Any()) return;

        // ----- KATEGORİLER -----
        var empresyonizm = new Category { Name = "Empresyonizm", Description = "Işık ve anlık izlenim odaklı 19. yy sonu akımı." };
        var kubizm = new Category { Name = "Kübizm", Description = "Geometrik parçalanma ve çoklu bakış açısı." };
        var modern = new Category { Name = "Modern Sanat", Description = "20. yy sonrası yenilikçi anlatım." };
        var soyut = new Category { Name = "Soyut", Description = "Somut nesneden bağımsız kompozisyon." };
        var surrealizm = new Category { Name = "Sürrealizm", Description = "Bilinçaltı ve rüya imgeleri." };

        ctx.Categories.AddRange(empresyonizm, kubizm, modern, soyut, surrealizm);
        ctx.SaveChanges();

        // ----- SANATÇILAR -----
        var monet = new Artist { FullName = "Claude Monet", Nationality = "Fransız", BirthYear = 1840, Bio = "Empresyonizmin öncüsü." };
        var picasso = new Artist { FullName = "Pablo Picasso", Nationality = "İspanyol", BirthYear = 1881, Bio = "Kübizmin kurucularından." };
        var dali = new Artist { FullName = "Salvador Dalí", Nationality = "İspanyol", BirthYear = 1904, Bio = "Sürrealizmin usta ismi." };
        var kandinsky = new Artist { FullName = "Wassily Kandinsky", Nationality = "Rus", BirthYear = 1866, Bio = "Soyut sanatın kurucusu." };
        var warhol = new Artist { FullName = "Andy Warhol", Nationality = "Amerikalı", BirthYear = 1928, Bio = "Pop art akımının lideri." };
        var frida = new Artist { FullName = "Frida Kahlo", Nationality = "Meksikalı", BirthYear = 1907, Bio = "Otobiyografik sürrealizm." };

        ctx.Artists.AddRange(monet, picasso, dali, kandinsky, warhol, frida);
        ctx.SaveChanges();

        // ----- ESERLER -----
        ctx.Artworks.AddRange(
            new Artwork { Title = "Nilüferler", Year = 1906, Medium = "Yağlı boya", EstimatedPrice = 1_200_000, ArtistId = monet.ArtistId, CategoryId = empresyonizm.CategoryId, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/0/0e/Claude_Monet_-_Water_Lilies_-_1906%2C_Ryerson.jpg/640px-Claude_Monet_-_Water_Lilies_-_1906%2C_Ryerson.jpg" },
            new Artwork { Title = "İzlenim, Gündoğumu", Year = 1872, Medium = "Yağlı boya", EstimatedPrice = 900_000, ArtistId = monet.ArtistId, CategoryId = empresyonizm.CategoryId, ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/5/59/Monet_-_Impression%2C_Sunrise.jpg/640px-Monet_-_Impression%2C_Sunrise.jpg" },
            new Artwork { Title = "Avignon'lu Kızlar", Year = 1907, Medium = "Yağlı boya", EstimatedPrice = 2_500_000, ArtistId = picasso.ArtistId, CategoryId = kubizm.CategoryId, ImageUrl = "https://upload.wikimedia.org/wikipedia/en/thumb/4/4c/Les_Demoiselles_d%27Avignon.jpg/640px-Les_Demoiselles_d%27Avignon.jpg" },
            new Artwork { Title = "Guernica", Year = 1937, Medium = "Yağlı boya", EstimatedPrice = 4_000_000, ArtistId = picasso.ArtistId, CategoryId = kubizm.CategoryId, ImageUrl = "https://upload.wikimedia.org/wikipedia/en/thumb/7/74/PicassoGuernica.jpg/640px-PicassoGuernica.jpg" },
            new Artwork { Title = "Belleğin Azmi", Year = 1931, Medium = "Yağlı boya", EstimatedPrice = 1_800_000, ArtistId = dali.ArtistId, CategoryId = surrealizm.CategoryId, ImageUrl = "https://upload.wikimedia.org/wikipedia/en/thumb/d/dd/The_Persistence_of_Memory.jpg/640px-The_Persistence_of_Memory.jpg" },
            new Artwork { Title = "Kompozisyon VIII", Year = 1923, Medium = "Yağlı boya", EstimatedPrice = 750_000, ArtistId = kandinsky.ArtistId, CategoryId = soyut.CategoryId, ImageUrl = "https://upload.wikimedia.org/wikipedia/en/thumb/2/27/Vassily_Kandinsky%2C_1923_-_Composition_8%2C_huile_sur_toile%2C_140_cm_x_201_cm%2C_Mus%C3%A9e_Guggenheim%2C_New_York.jpg/640px-Vassily_Kandinsky%2C_1923_-_Composition_8%2C_huile_sur_toile%2C_140_cm_x_201_cm%2C_Mus%C3%A9e_Guggenheim%2C_New_York.jpg" },
            new Artwork { Title = "Sarı-Kırmızı-Mavi", Year = 1925, Medium = "Yağlı boya", EstimatedPrice = 600_000, ArtistId = kandinsky.ArtistId, CategoryId = soyut.CategoryId },
            new Artwork { Title = "Campbell Çorba Konservesi", Year = 1962, Medium = "Serigrafi", EstimatedPrice = 950_000, ArtistId = warhol.ArtistId, CategoryId = modern.CategoryId, ImageUrl = "https://upload.wikimedia.org/wikipedia/en/thumb/2/24/Campbells_Soup_Cans_MOMA.jpg/640px-Campbells_Soup_Cans_MOMA.jpg" },
            new Artwork { Title = "İki Frida", Year = 1939, Medium = "Yağlı boya", EstimatedPrice = 1_100_000, ArtistId = frida.ArtistId, CategoryId = surrealizm.CategoryId, ImageUrl = "https://upload.wikimedia.org/wikipedia/en/thumb/d/de/Las_Dos_Fridas.jpg/640px-Las_Dos_Fridas.jpg" },
            new Artwork { Title = "Marilyn Diptik", Year = 1962, Medium = "Serigrafi", EstimatedPrice = 3_200_000, ArtistId = warhol.ArtistId, CategoryId = modern.CategoryId }
        );
        ctx.SaveChanges();

        // ----- SERGİLER -----
        ctx.Exhibitions.AddRange(
            new Exhibition { Title = "Monet Retrospektif", ArtistId = monet.ArtistId, StartDate = new DateOnly(2025, 3, 1), EndDate = new DateOnly(2025, 6, 30), VenueName = "Pera Müzesi", Description = "Empresyonist ustanın 100 eseri." },
            new Exhibition { Title = "Picasso ve Kübizm", ArtistId = picasso.ArtistId, StartDate = new DateOnly(2025, 5, 15), EndDate = new DateOnly(2025, 9, 15), VenueName = "İstanbul Modern", Description = "Kübizmin doğuşu ve etkisi." },
            new Exhibition { Title = "Dalí ve Rüyalar", ArtistId = dali.ArtistId, StartDate = new DateOnly(2025, 9, 1), EndDate = new DateOnly(2025, 12, 20), VenueName = "Sakıp Sabancı Müzesi", Description = "Sürrealist bilinçaltı yolculuğu." },
            new Exhibition { Title = "Warhol Pop", ArtistId = warhol.ArtistId, StartDate = new DateOnly(2026, 1, 10), EndDate = new DateOnly(2026, 4, 10), VenueName = "Arter", Description = "Pop art'ın efsane figürleri." },
            new Exhibition { Title = "Frida'nın Dünyası", ArtistId = frida.ArtistId, StartDate = new DateOnly(2026, 3, 5), EndDate = new DateOnly(2026, 6, 15), VenueName = "İzmir Sanat Merkezi", Description = "Otobiyografik sürrealizm." }
        );
        ctx.SaveChanges();

        // ----- SATIŞLAR -----
        var art1 = ctx.Artworks.First(x => x.Title == "Nilüferler");
        var art2 = ctx.Artworks.First(x => x.Title == "Guernica");
        var art3 = ctx.Artworks.First(x => x.Title == "Belleğin Azmi");
        var art4 = ctx.Artworks.First(x => x.Title == "İki Frida");
        var art5 = ctx.Artworks.First(x => x.Title == "Campbell Çorba Konservesi");
        var art6 = ctx.Artworks.First(x => x.Title == "Kompozisyon VIII");
        var art7 = ctx.Artworks.First(x => x.Title == "Marilyn Diptik");

        ctx.Sales.AddRange(
            new Sale { ArtworkId = art1.ArtworkId, BuyerName = "Ayşe Yılmaz",     SalePrice = 1_250_000, SaleDate = new DateOnly(2025, 4, 12) },
            new Sale { ArtworkId = art2.ArtworkId, BuyerName = "Mehmet Demir",    SalePrice = 4_100_000, SaleDate = new DateOnly(2025, 6, 3)  },
            new Sale { ArtworkId = art3.ArtworkId, BuyerName = "Zeynep Kaya",     SalePrice = 1_850_000, SaleDate = new DateOnly(2025, 7, 25) },
            new Sale { ArtworkId = art4.ArtworkId, BuyerName = "Elif Öztürk",     SalePrice = 1_120_000, SaleDate = new DateOnly(2025, 9, 18) },
            new Sale { ArtworkId = art5.ArtworkId, BuyerName = "Can Arslan",      SalePrice = 970_000,   SaleDate = new DateOnly(2026, 1, 20) },
            new Sale { ArtworkId = art6.ArtworkId, BuyerName = "Deniz Şahin",     SalePrice = 780_000,   SaleDate = new DateOnly(2026, 2, 4)  },
            new Sale { ArtworkId = art7.ArtworkId, BuyerName = "Berk Kılıç",      SalePrice = 3_350_000, SaleDate = new DateOnly(2026, 5, 30) },
            new Sale { ArtworkId = art1.ArtworkId, BuyerName = "Nazlı Aksoy",     SalePrice = 1_200_000, SaleDate = new DateOnly(2026, 6, 10) }
        );
        ctx.SaveChanges();
    }
}
