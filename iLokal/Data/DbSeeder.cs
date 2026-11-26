using iLokal.Models;

namespace iLokal.Data;

// Loads realistic sample data the first time the app runs (only when tables are empty)
public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (!db.Regions.Any())
        {
            db.Regions.AddRange(
                new Region { RegionName = "National Capital Region", Division = "Luzon", Description = "Metro Manila" },
                new Region { RegionName = "Cordillera Administrative Region", Division = "Luzon", Description = "Mountain provinces of northern Luzon" },
                new Region { RegionName = "Ilocos Region", Division = "Luzon", Description = "Region I" },
                new Region { RegionName = "Cagayan Valley", Division = "Luzon", Description = "Region II" },
                new Region { RegionName = "Central Luzon", Division = "Luzon", Description = "Region III" },
                new Region { RegionName = "CALABARZON", Division = "Luzon", Description = "Region IV-A" },
                new Region { RegionName = "MIMAROPA", Division = "Luzon", Description = "Region IV-B" },
                new Region { RegionName = "Bicol Region", Division = "Luzon", Description = "Region V" },
                new Region { RegionName = "Western Visayas", Division = "Visayas", Description = "Region VI" },
                new Region { RegionName = "Central Visayas", Division = "Visayas", Description = "Region VII" },
                new Region { RegionName = "Eastern Visayas", Division = "Visayas", Description = "Region VIII" },
                new Region { RegionName = "Zamboanga Peninsula", Division = "Mindanao", Description = "Region IX" },
                new Region { RegionName = "Northern Mindanao", Division = "Mindanao", Description = "Region X" },
                new Region { RegionName = "Davao Region", Division = "Mindanao", Description = "Region XI" },
                new Region { RegionName = "SOCCSKSARGEN", Division = "Mindanao", Description = "Region XII" },
                new Region { RegionName = "Caraga", Division = "Mindanao", Description = "Region XIII" },
                new Region { RegionName = "BARMM", Division = "Mindanao", Description = "Bangsamoro Autonomous Region" });
            db.SaveChanges();
        }

        if (!db.Categories.Any())
        {
            db.Categories.AddRange(
                new Category { CategoryName = "Food" },
                new Category { CategoryName = "Beverages" },
                new Category { CategoryName = "Crafts" },
                new Category { CategoryName = "Textiles" },
                new Category { CategoryName = "Home Decor" },
                new Category { CategoryName = "Beauty & Wellness" });
            db.SaveChanges();
        }

        // Users come before sellers because every seller is owned by a user
        if (!db.Users.Any())
        {
            db.Users.AddRange(
                new User { FullName = "Maria Santos", Email = "maria@example.com", PasswordHash = PasswordHelper.Hash("Password123"), Phone = "09171234567", Role = "Customer" },
                new User { FullName = "Juan Dela Cruz", Email = "juan@example.com", PasswordHash = PasswordHelper.Hash("Password123"), Phone = "09181234567", Role = "Customer" },
                new User { FullName = "Ana Reyes", Email = "ana.reyes@example.com", PasswordHash = PasswordHelper.Hash("Password123"), Phone = "09191234567", Role = "Seller" },
                new User { FullName = "Ben Lim", Email = "ben.lim@example.com", PasswordHash = PasswordHelper.Hash("Password123"), Phone = "09201234567", Role = "Seller" },
                new User { FullName = "Carla Tan", Email = "carla.tan@example.com", PasswordHash = PasswordHelper.Hash("Password123"), Phone = "09211234567", Role = "Seller" });
            db.SaveChanges();
        }

        // One address per user (customers ship to their own region; seller owners use their business region)
        if (!db.Addresses.Any())
        {
            int Rg(string name) => db.Regions.First(r => r.RegionName.StartsWith(name)).RegionID;
            int U(string email) => db.Users.First(u => u.Email == email).UserID;

            db.Addresses.AddRange(
                new Address { UserID = U("maria@example.com"), RegionID = Rg("National Capital"), StreetAddress = "12 Mabini Street, Brgy. San Antonio", City = "Quezon City", PostalCode = "1100" },
                new Address { UserID = U("juan@example.com"), RegionID = Rg("Central Visayas"), StreetAddress = "45 Osmena Boulevard", City = "Cebu City", PostalCode = "6000" },
                new Address { UserID = U("ana.reyes@example.com"), RegionID = Rg("Ilocos"), StreetAddress = "8 Crisologo Street", City = "Vigan", PostalCode = "2700" },
                new Address { UserID = U("ben.lim@example.com"), RegionID = Rg("Davao"), StreetAddress = "21 Roxas Avenue", City = "Davao City", PostalCode = "8000" },
                new Address { UserID = U("carla.tan@example.com"), RegionID = Rg("Western Visayas"), StreetAddress = "3 Iznart Street", City = "Iloilo City", PostalCode = "5000" });
            db.SaveChanges();
        }

        // Hidden Local discovery labels
        if (!db.DiscoveryLabels.Any())
        {
            db.DiscoveryLabels.AddRange(
                new DiscoveryLabel { LabelName = "Newly Listed", Description = "Recently added to iLokal." },
                new DiscoveryLabel { LabelName = "Low Exposure", Description = "Few shoppers have seen this product yet." },
                new DiscoveryLabel { LabelName = "Rising", Description = "Gaining attention quickly." },
                new DiscoveryLabel { LabelName = "Hidden Gem", Description = "A local favorite that deserves more eyes." });
            db.SaveChanges();
        }

        // Local Product Passport: badges and challenges
        if (!db.Badges.Any())
        {
            db.Badges.AddRange(
                new Badge { BadgeName = "First Stamp", Description = "Collected your first regional stamp.", RequiredStamps = 1 },
                new Badge { BadgeName = "Island Hopper", Description = "Collected stamps from 5 regions.", RequiredStamps = 5 },
                new Badge { BadgeName = "Region Explorer", Description = "Collected stamps from 3 different regions.", RequiredStamps = 3 },
                new Badge { BadgeName = "Cacao Connoisseur", Description = "Bought Davao food products.", RequiredStamps = 1 },
                new Badge { BadgeName = "Coffee Lover", Description = "Bought a local coffee or beverage.", RequiredStamps = 1 });
            db.SaveChanges();
        }

        if (!db.Challenges.Any())
        {
            int B(string name) => db.Badges.First(b => b.BadgeName == name).BadgeID;
            int Rg(string name) => db.Regions.First(r => r.RegionName.StartsWith(name)).RegionID;
            int Cg(string name) => db.Categories.First(c => c.CategoryName == name).CategoryID;

            db.Challenges.AddRange(
                new Challenge { Title = "Collect 3 regions", Description = "Buy products from 3 different regions.", BadgeID = B("Region Explorer") },
                new Challenge { Title = "Taste of Davao", Description = "Buy a food product from the Davao Region.", RegionID = Rg("Davao"), CategoryID = Cg("Food"), BadgeID = B("Cacao Connoisseur") },
                new Challenge { Title = "Coffee Trail", Description = "Buy any beverage product.", CategoryID = Cg("Beverages"), BadgeID = B("Coffee Lover") });
            db.SaveChanges();
        }

        if (!db.Sellers.Any())
        {
            int R(string name) => db.Regions.First(r => r.RegionName.StartsWith(name)).RegionID;
            int C(string name) => db.Categories.First(c => c.CategoryName == name).CategoryID;
            int Owner(string email) => db.Users.First(u => u.Email == email).UserID;

            var weavers = new Seller { UserID = Owner("ana.reyes@example.com"), RegionID = R("Ilocos"), BusinessName = "Ilocos Weavers Co.", ContactInfo = "weavers@example.com", VerificationStatus = "Verified" };
            var cacao = new Seller { UserID = Owner("ben.lim@example.com"), RegionID = R("Davao"), BusinessName = "Davao Cacao House", ContactInfo = "0917-000-0001", VerificationStatus = "Verified" };
            var iloilo = new Seller { UserID = Owner("carla.tan@example.com"), RegionID = R("Western Visayas"), BusinessName = "Iloilo Heritage Delicacies", ContactInfo = "iloilo@example.com", VerificationStatus = "Verified" };
            var cebu = new Seller { UserID = Owner("ben.lim@example.com"), RegionID = R("Central Visayas"), BusinessName = "Cebu Sweet Harvest", ContactInfo = "0917-000-0002", VerificationStatus = "Pending" };
            var coffee = new Seller { UserID = Owner("ana.reyes@example.com"), RegionID = R("Cordillera"), BusinessName = "Cordillera Coffee Collective", ContactInfo = "coffee@example.com", VerificationStatus = "Verified" };
            var barako = new Seller { UserID = Owner("carla.tan@example.com"), RegionID = R("CALABARZON"), BusinessName = "Batangas Barako Farm", ContactInfo = "0917-000-0003", VerificationStatus = "Verified" };
            db.Sellers.AddRange(weavers, cacao, iloilo, cebu, coffee, barako);
            db.SaveChanges();

            db.Products.AddRange(
                new Product { SellerID = weavers.SellerID, RegionID = weavers.RegionID, CreatedAt = DateTime.Now.AddDays(-40), CategoryID = C("Textiles"), ProductName = "Inabel Table Runner", Description = "Handwoven Ilocano textile with traditional patterns.", Price = 450m, StockQuantity = 12 },
                new Product { SellerID = weavers.SellerID, RegionID = weavers.RegionID, CreatedAt = DateTime.Now.AddDays(-35), CategoryID = C("Textiles"), ProductName = "Inabel Throw Blanket", Description = "Soft woven cotton blanket made on a traditional loom.", Price = 1200m, StockQuantity = 5 },
                new Product { SellerID = weavers.SellerID, RegionID = weavers.RegionID, CreatedAt = DateTime.Now.AddDays(-30), CategoryID = C("Crafts"), ProductName = "Abel Coin Purse", Description = "Small handwoven purse in bright colors.", Price = 180m, StockQuantity = 22 },
                new Product { SellerID = cacao.SellerID, RegionID = cacao.RegionID, CreatedAt = DateTime.Now.AddDays(-25), CategoryID = C("Food"), ProductName = "Dark Chocolate Tablea", Description = "Stone-ground Davao cacao for traditional sikwate.", Price = 220m, StockQuantity = 30 },
                new Product { SellerID = cacao.SellerID, RegionID = cacao.RegionID, CreatedAt = DateTime.Now.AddDays(-20), CategoryID = C("Food"), ProductName = "Roasted Cacao Nibs", Description = "Crunchy cacao nibs for baking and smoothies.", Price = 180m, StockQuantity = 0 },
                new Product { SellerID = iloilo.SellerID, RegionID = iloilo.RegionID, CreatedAt = DateTime.Now.AddDays(-18), CategoryID = C("Food"), ProductName = "Biscocho Hato", Description = "Crisp sweet bread from Iloilo, a local favorite.", Price = 150m, StockQuantity = 40 },
                new Product { SellerID = iloilo.SellerID, RegionID = iloilo.RegionID, CreatedAt = DateTime.Now.AddDays(-12), CategoryID = C("Food"), ProductName = "Barquillos Tin", Description = "Thin rolled wafers packed in a reusable tin.", Price = 120m, StockQuantity = 25 },
                new Product { SellerID = cebu.SellerID, RegionID = cebu.RegionID, CreatedAt = DateTime.Now.AddDays(-3), CategoryID = C("Food"), ProductName = "Dried Mangoes 150g", Description = "Sweet Cebu mangoes, naturally dried.", Price = 95m, StockQuantity = 80 },
                new Product { SellerID = cebu.SellerID, RegionID = cebu.RegionID, CreatedAt = DateTime.Now.AddDays(-2), CategoryID = C("Food"), ProductName = "Cebu Rosquillos", Description = "Buttery ring-shaped cookies from Liloan.", Price = 130m, StockQuantity = 20 },
                new Product { SellerID = coffee.SellerID, RegionID = coffee.RegionID, CreatedAt = DateTime.Now.AddDays(-15), CategoryID = C("Beverages"), ProductName = "Benguet Arabica Coffee 250g", Description = "Highland arabica, medium roast.", Price = 380m, StockQuantity = 18 },
                new Product { SellerID = coffee.SellerID, RegionID = coffee.RegionID, CreatedAt = DateTime.Now.AddDays(-6), CategoryID = C("Beverages"), ProductName = "Sagada Whole Bean 200g", Description = "Single-origin beans from Sagada.", Price = 420m, StockQuantity = 10 },
                new Product { SellerID = barako.SellerID, RegionID = barako.RegionID, CreatedAt = DateTime.Now.AddDays(-1), CategoryID = C("Beverages"), ProductName = "Kapeng Barako 250g", Description = "Strong, bold Batangas liberica coffee.", Price = 280m, StockQuantity = 35 });
            db.SaveChanges();
        }

        // Tag a few products with discovery labels (a product can have several)
        if (!db.ProductDiscoveryLabels.Any() && db.Products.Any() && db.DiscoveryLabels.Any())
        {
            int L(string name) => db.DiscoveryLabels.First(l => l.LabelName == name).LabelID;
            int P(string name) => db.Products.First(x => x.ProductName == name).ProductID;

            db.ProductDiscoveryLabels.AddRange(
                new ProductDiscoveryLabel { ProductID = P("Dried Mangoes 150g"), LabelID = L("Newly Listed") },
                new ProductDiscoveryLabel { ProductID = P("Cebu Rosquillos"), LabelID = L("Newly Listed") },
                new ProductDiscoveryLabel { ProductID = P("Kapeng Barako 250g"), LabelID = L("Newly Listed") },
                new ProductDiscoveryLabel { ProductID = P("Kapeng Barako 250g"), LabelID = L("Rising") },
                new ProductDiscoveryLabel { ProductID = P("Abel Coin Purse"), LabelID = L("Low Exposure") },
                new ProductDiscoveryLabel { ProductID = P("Inabel Throw Blanket"), LabelID = L("Hidden Gem") },
                new ProductDiscoveryLabel { ProductID = P("Barquillos Tin"), LabelID = L("Low Exposure") },
                new ProductDiscoveryLabel { ProductID = P("Sagada Whole Bean 200g"), LabelID = L("Hidden Gem") },
                new ProductDiscoveryLabel { ProductID = P("Dark Chocolate Tablea"), LabelID = L("Rising") });
            db.SaveChanges();
        }
    }
}
