using System;
using System.Collections.Generic;

namespace ProjectDdFirst.Helpers;

public static class BrandLogoHelper
{
    private const string BaseUrl =
        "https://cdn.jsdelivr.net/gh/filippofilip95/car-logos-dataset@master/logos/optimized/";

    private static readonly Dictionary<string, string> KnownBrands =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["BMW"]            = "bmw",
            ["Audi"]           = "audi",
            ["Mercedes"]       = "mercedes-benz",
            ["Mercedes-Benz"]  = "mercedes-benz",
            ["Mercedes Benz"]  = "mercedes-benz",
            ["Toyota"]         = "toyota",
            ["Honda"]          = "honda",
            ["Ford"]           = "ford",
            ["Volkswagen"]     = "volkswagen",
            ["VW"]             = "volkswagen",
            ["Tesla"]          = "tesla",
            ["Ferrari"]        = "ferrari",
            ["Lamborghini"]    = "lamborghini",
            ["Porsche"]        = "porsche",
            ["Renault"]        = "renault",
            ["Peugeot"]        = "peugeot",
            ["Fiat"]           = "fiat",
            ["Hyundai"]        = "hyundai",
            ["Kia"]            = "kia",
            ["Nissan"]         = "nissan",
            ["Mazda"]          = "mazda",
            ["Volvo"]          = "volvo",
            ["Subaru"]         = "subaru",
            ["Mitsubishi"]     = "mitsubishi",
            ["Opel"]           = "opel",
            ["Skoda"]          = "skoda",
            ["Skoda Auto"]     = "skoda",
            ["Suzuki"]         = "suzuki",
            ["Land Rover"]     = "land-rover",
            ["Range Rover"]    = "land-rover",
            ["Jaguar"]         = "jaguar",
            ["Bentley"]        = "bentley",
            ["Rolls-Royce"]    = "rolls-royce",
            ["Rolls Royce"]    = "rolls-royce",
            ["Bugatti"]        = "bugatti",
            ["Maserati"]       = "maserati",
            ["Aston Martin"]   = "aston-martin",
            ["Aston-Martin"]   = "aston-martin",
            ["Citroen"]        = "citroen",
            ["Citroën"]        = "citroen",
            ["Dacia"]          = "dacia",
            ["Mini"]           = "mini",
            ["MINI"]           = "mini",
            ["Lexus"]          = "lexus",
            ["Chevrolet"]      = "chevrolet",
            ["Jeep"]           = "jeep",
            ["Acura"]          = "acura",
            ["Infiniti"]       = "infiniti",
            ["Cadillac"]       = "cadillac",
            ["Chrysler"]       = "chrysler",
            ["Dodge"]          = "dodge",
            ["Buick"]          = "buick",
            ["GMC"]            = "gmc",
            ["Lincoln"]        = "lincoln",
            ["Mclaren"]        = "mclaren",
            ["McLaren"]        = "mclaren",
            ["Pagani"]         = "pagani",
            ["Koenigsegg"]     = "koenigsegg",
            ["Alfa Romeo"]     = "alfa-romeo",
            ["Alpine"]         = "alpine",
            ["Genesis"]        = "genesis",
            ["Smart"]          = "smart"
        };

    private static readonly Dictionary<string, string> BrandColors =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["BMW"]            = "#1c69d4",
            ["Audi"]           = "#cc0000",
            ["Mercedes"]       = "#7d7d7d",
            ["Mercedes-Benz"]  = "#7d7d7d",
            ["Toyota"]         = "#eb0a1e",
            ["Honda"]          = "#cc0000",
            ["Ford"]           = "#1c5fa3",
            ["Volkswagen"]     = "#001e50",
            ["Tesla"]          = "#cc0000",
            ["Ferrari"]        = "#fff200",
            ["Lamborghini"]    = "#ffcc00",
            ["Porsche"]        = "#cba85c",
            ["Renault"]        = "#ffcc33",
            ["Peugeot"]        = "#1c2526",
            ["Fiat"]           = "#a30019",
            ["Hyundai"]        = "#002c5f",
            ["Kia"]            = "#bb1f30",
            ["Nissan"]         = "#c3002f",
            ["Mazda"]          = "#1a1a1a",
            ["Volvo"]          = "#1c1f2a",
            ["Subaru"]         = "#0033a0",
            ["Tofas"]          = "#003c8f",
            ["Togg"]           = "#0a3d62"
        };

    /// <summary>
    /// Marka adi icin CDN logo URL'i dondurur.
    /// </summary>
    public static string GetLogoUrl(string? brandName)
    {
        if (string.IsNullOrWhiteSpace(brandName))
            return "";

        var key = brandName.Trim();

        if (KnownBrands.TryGetValue(key, out var slug))
            return BaseUrl + slug + ".png";

        // Fallback: try a slugified version of the name
        var fallback = Slugify(key);
        return BaseUrl + fallback + ".png";
    }

    /// <summary>
    /// Marka icin renk paletinde tanimliysa hex renk dondurur.
    /// </summary>
    public static string GetBrandColor(string? brandName)
    {
        if (string.IsNullOrWhiteSpace(brandName))
            return "#ff5e1f";

        if (BrandColors.TryGetValue(brandName.Trim(), out var color))
            return color;

        // Marka adi yoksa adin karakter kodundan deterministik renk uret
        return DeriveColor(brandName);
    }

    /// <summary>
    /// Marka adinin bas harfini dondurur (fallback rozet icin).
    /// </summary>
    public static string GetInitial(string? brandName)
    {
        if (string.IsNullOrWhiteSpace(brandName))
            return "?";

        return brandName.Trim()[0].ToString().ToUpperInvariant();
    }

    private static string Slugify(string name)
    {
        return name.ToLowerInvariant()
            .Replace(" ", "-")
            .Replace("ı", "i")
            .Replace("ş", "s")
            .Replace("ç", "c")
            .Replace("ü", "u")
            .Replace("ö", "o")
            .Replace("ğ", "g")
            .Replace("é", "e")
            .Replace("ë", "e");
    }

    private static string DeriveColor(string name)
    {
        int sum = 0;
        foreach (var c in name) sum += c;

        var palette = new[]
        {
            "#ff5e1f", "#e63946", "#1c5fa3", "#2a9d8f", "#7c3aed",
            "#0f766e", "#b91c1c", "#1e293b", "#dc2626", "#0369a1"
        };
        return palette[sum % palette.Length];
    }
}
