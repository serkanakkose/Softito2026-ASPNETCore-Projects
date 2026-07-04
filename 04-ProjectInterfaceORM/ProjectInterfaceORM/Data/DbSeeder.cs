using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProjectInterfaceORM.Data.Context;
using ProjectInterfaceORM.Models.Admin;
using ProjectInterfaceORM.Models.User;

namespace ProjectInterfaceORM.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole<int>>>();
            var userManager = services.GetRequiredService<UserManager<AppUser>>();
            var db = services.GetRequiredService<AppDbContext>();

            await db.Database.MigrateAsync();

            // 1) Roller
            foreach (var roleName in new[] { "Admin", "User" })
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                    await roleManager.CreateAsync(new IdentityRole<int> { Name = roleName });
            }

            // 2) Admin kullanıcı — standart test hesabı
            var admin = await userManager.FindByEmailAsync("admin@test.com");
            if (admin == null)
            {
                admin = new AppUser
                {
                    UserName = "admin@test.com",
                    Email = "admin@test.com",
                    FullName = "Sistem Yöneticisi",
                    EmailConfirmed = true,
                    WalletBalance = 0
                };
                var result = await userManager.CreateAsync(admin, "Admin123!");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");
            }

            // 2.5) Standart test user — tüm projelerde ortak
            if (await userManager.FindByEmailAsync("user@test.com") == null)
            {
                var standardUser = new AppUser
                {
                    UserName = "user@test.com",
                    Email = "user@test.com",
                    FullName = "Test Kullanıcı",
                    EmailConfirmed = true,
                    WalletBalance = 500m
                };
                var result = await userManager.CreateAsync(standardUser, "User123!");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(standardUser, "User");
            }

            // 3) Test User'lar
            var testUsers = new[]
            {
                new { Email = "ahmet@test.com",   FullName = "Ahmet Yılmaz",  Wallet = 500m },
                new { Email = "ayse@test.com",    FullName = "Ayşe Kaya",     Wallet = 1200m },
                new { Email = "mehmet@test.com",  FullName = "Mehmet Demir",  Wallet = 350m }
            };
            foreach (var tu in testUsers)
            {
                if (await userManager.FindByEmailAsync(tu.Email) == null)
                {
                    var user = new AppUser
                    {
                        UserName = tu.Email,
                        Email = tu.Email,
                        FullName = tu.FullName,
                        EmailConfirmed = true,
                        WalletBalance = tu.Wallet
                    };
                    var result = await userManager.CreateAsync(user, "User123!");
                    if (result.Succeeded)
                        await userManager.AddToRoleAsync(user, "User");
                }
            }

            // 4) Şubeler
            if (!await db.Branches.AnyAsync())
            {
                db.Branches.AddRange(
                    new Branch { Name = "Levent Plaza",      City = "İstanbul", Address = "Levent Mah. Büyükdere Cad. No:12, Beşiktaş" },
                    new Branch { Name = "Kadıköy Hub",       City = "İstanbul", Address = "Caferağa Mah. Moda Cad. No:45, Kadıköy" },
                    new Branch { Name = "Çankaya Workspace", City = "Ankara",   Address = "Tunalı Hilmi Cad. No:88, Çankaya" },
                    new Branch { Name = "Konak Office",      City = "İzmir",    Address = "Alsancak Mah. Cumhuriyet Bulvarı No:120" }
                );
                await db.SaveChangesAsync();
            }

            // 5) Özellikler (Amenities)
            if (!await db.Amenities.AnyAsync())
            {
                db.Amenities.AddRange(
                    new Amenity { Name = "Fiber İnternet",    IconCss = "bi-wifi" },
                    new Amenity { Name = "Projeksiyon",       IconCss = "bi-projector" },
                    new Amenity { Name = "Beyaz Tahta",       IconCss = "bi-easel" },
                    new Amenity { Name = "Kahve Makinesi",    IconCss = "bi-cup-hot" },
                    new Amenity { Name = "Yazıcı",            IconCss = "bi-printer" },
                    new Amenity { Name = "Klima",             IconCss = "bi-snow" },
                    new Amenity { Name = "Video Konferans",   IconCss = "bi-camera-video" },
                    new Amenity { Name = "Ses Sistemi",       IconCss = "bi-mic" }
                );
                await db.SaveChangesAsync();
            }

            // 6) Odalar + Oda-Özellik ilişkileri
            if (!await db.WorkspaceRooms.AnyAsync())
            {
                var branches = await db.Branches.ToListAsync();
                var amenities = await db.Amenities.ToListAsync();

                var rooms = new List<(WorkspaceRoom Room, string[] AmenityNames)>
                {
                    (new WorkspaceRoom { BranchId = branches[0].Id, RoomName = "Boğaz Manzaralı Salon",   Capacity = 12, PricePerHour = 350m, ImageUrl = "/img/rooms/default.svg" },
                        new[] { "Fiber İnternet", "Projeksiyon", "Beyaz Tahta", "Video Konferans", "Klima" }),

                    (new WorkspaceRoom { BranchId = branches[0].Id, RoomName = "Workshop Odası",          Capacity = 8,  PricePerHour = 220m, ImageUrl = "/img/rooms/default.svg" },
                        new[] { "Fiber İnternet", "Beyaz Tahta", "Kahve Makinesi" }),

                    (new WorkspaceRoom { BranchId = branches[1].Id, RoomName = "Moda Toplantı Salonu",    Capacity = 10, PricePerHour = 280m, ImageUrl = "/img/rooms/default.svg" },
                        new[] { "Fiber İnternet", "Projeksiyon", "Klima", "Ses Sistemi" }),

                    (new WorkspaceRoom { BranchId = branches[1].Id, RoomName = "Küçük Stüdyo",            Capacity = 4,  PricePerHour = 150m, ImageUrl = "/img/rooms/default.svg" },
                        new[] { "Fiber İnternet", "Yazıcı", "Kahve Makinesi" }),

                    (new WorkspaceRoom { BranchId = branches[2].Id, RoomName = "Ankara Konferans Salonu", Capacity = 20, PricePerHour = 450m, ImageUrl = "/img/rooms/default.svg" },
                        new[] { "Fiber İnternet", "Projeksiyon", "Ses Sistemi", "Klima", "Video Konferans" }),

                    (new WorkspaceRoom { BranchId = branches[3].Id, RoomName = "İzmir Açık Ofis",         Capacity = 6,  PricePerHour = 180m, ImageUrl = "/img/rooms/default.svg" },
                        new[] { "Fiber İnternet", "Yazıcı", "Klima" })
                };

                foreach (var (room, _) in rooms) db.WorkspaceRooms.Add(room);
                await db.SaveChangesAsync();

                foreach (var (room, amenityNames) in rooms)
                {
                    foreach (var an in amenityNames)
                    {
                        var a = amenities.First(x => x.Name == an);
                        db.RoomAmenities.Add(new RoomAmenity { WorkspaceRoomId = room.Id, AmenityId = a.Id });
                    }
                }
                await db.SaveChangesAsync();
            }

            // 7) Örnek rezervasyonlar
            if (!await db.Reservations.AnyAsync())
            {
                var ahmet = await userManager.FindByEmailAsync("ahmet@test.com");
                var ayse = await userManager.FindByEmailAsync("ayse@test.com");
                var firstRoom = await db.WorkspaceRooms.OrderBy(r => r.Id).FirstAsync();
                var secondRoom = await db.WorkspaceRooms.OrderBy(r => r.Id).Skip(2).FirstAsync();

                db.Reservations.AddRange(
                    new Reservation
                    {
                        AppUserId = ahmet!.Id,
                        WorkspaceRoomId = firstRoom.Id,
                        ReservationDate = DateTime.Today.AddDays(2),
                        StartTime = new TimeSpan(10, 0, 0),
                        EndTime = new TimeSpan(13, 0, 0),
                        TotalPrice = firstRoom.PricePerHour * 3,
                        IsApproved = true
                    },
                    new Reservation
                    {
                        AppUserId = ahmet.Id,
                        WorkspaceRoomId = secondRoom.Id,
                        ReservationDate = DateTime.Today.AddDays(5),
                        StartTime = new TimeSpan(14, 0, 0),
                        EndTime = new TimeSpan(17, 0, 0),
                        TotalPrice = secondRoom.PricePerHour * 3,
                        IsApproved = false
                    },
                    new Reservation
                    {
                        AppUserId = ayse!.Id,
                        WorkspaceRoomId = firstRoom.Id,
                        ReservationDate = DateTime.Today.AddDays(-3),
                        StartTime = new TimeSpan(9, 0, 0),
                        EndTime = new TimeSpan(11, 0, 0),
                        TotalPrice = firstRoom.PricePerHour * 2,
                        IsApproved = true
                    }
                );
                await db.SaveChangesAsync();
            }
        }
    }
}
