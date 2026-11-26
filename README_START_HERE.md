# iLokal: A Regional Local Goods Marketplace (ASP.NET Core MVC + EF Core + SQL Server)

NOTE: This code was written without being compiled (no .NET SDK was available when the 21-table update was made). Open it in Visual Studio and fix any small
errors Visual Studio highlights before your demo. Run it once end to end before presenting.

## 1. Run it (Visual Studio 2022 or later, .NET 9 SDK, SQL Server LocalDB)

1. Open `iLokal.sln`.
   - If you use .NET 10, open `iLokal/iLokal.csproj` and change `net9.0` to `net10.0`
     and the three package versions from `9.0.0` to `10.0.0`.
2. Check the connection string in `iLokal/appsettings.json`. It uses LocalDB and the database name `iLokalDb`.
3. Open Tools > NuGet Package Manager > Package Manager Console (Default project: iLokal) and run:

       Add-Migration InitialCreate
       Update-Database

   If you ever created `iLokalDb` before (old script or the 7-table version), run `Drop-Database` first.
   The model now has 21 tables, so make sure there is no old `Migrations` folder before `Add-Migration`.
4. Press Ctrl + F5. On startup the app applies migrations and loads sample data
   (17 regions, 6 categories, 5 users, 5 addresses, 6 sellers, 12 products, 4 discovery labels, 5 badges,
   3 challenges) the first time only.
5. Database proof: View > SQL Server Object Explorer > (localdb)\MSSQLLocalDB > Databases > iLokalDb > Tables.
   Right-click a table > View Data.

The pages load Bootstrap and jQuery from a CDN, so the computer needs internet during the demo.

## 2. What is where

| Folder / file | What it does | Typical owner |
|---|---|---|
| Models/ | One C# class per table, with Data Annotations ([Required], [Range], [StringLength]) | Model Specialist |
| Data/AppDbContext.cs | Bridge between C# and SQL Server; one DbSet per table; delete rules and unique indexes | Model Specialist |
| Data/DbSeeder.cs | Sample data on first run | Model Specialist / QA |
| Program.cs, appsettings.json | Registers the DbContext and reads the connection string | Leader |
| Controllers/ProductsController.cs | List with filters, Create, Edit, Delete | Controller Specialist |
| Controllers/SellersController.cs | Sell landing page and Seller CRUD | Leader |
| Controllers/RegionsController.cs, CategoriesController.cs | Lookup table CRUD | Presenter |
| Controllers/UsersController.cs | User CRUD with password hashing and Role | QA |
| Controllers/CartsController.cs | View cart, add/remove items, checkout (creates Order, OrderItems, Payment) | Controller Specialist |
| Controllers/OrdersController.cs, ReviewsController.cs, AddressesController.cs | My orders, one review per purchased item, delivery addresses | Controller Specialist |
| Controllers/PassportController.cs, Services/PassportService.cs | Stamps, badges, challenges | Controller Specialist |
| Controllers/AccountController.cs, Services/CurrentUser.cs | "Shopping as" switcher (cookie, no password login) | Leader |
| Views/Shared/_Layout.cshtml, wwwroot/css/site.css | Navbar, alerts, styling | View Specialist |
| Views/Products/* and Views/Shared/_ProductCard.cshtml | Card grid, filter sidebar, forms | View Specialist |

## 3. How one request flows (learn this for the Q&A)

Example: adding a product.

1. Browser opens `/Products/Create`. `ProductsController.Create()` (GET) loads the Seller and Category
   dropdown data and returns the empty form (`Views/Products/Create.cshtml`).
2. The user fills the form and clicks Save. The browser sends a POST to `/Products/Create`.
3. ASP.NET builds a `Product` object from the form fields (model binding).
4. `Create(Product product)` (POST) checks `ModelState.IsValid`, which applies the Data Annotations on `Product`.
5. If invalid: the dropdowns are reloaded and the same view is shown with red error messages.
6. If valid: `_context.Add(product)` and `SaveChangesAsync()` make EF Core run an INSERT in SQL Server.
7. The controller sets `TempData["Success"]` and redirects to `Index`, which queries the products again
   and the green message appears from `_Layout.cshtml`.

## 3b. The 21 tables (final ERD)

- Core marketplace: Regions, Categories, Sellers, Products, Users
- Shopping and orders: Orders, OrderItems, Addresses, Carts, CartItems, Payments, Reviews
- Hidden Local: DiscoveryLabels, ProductDiscoveryLabels (many-to-many, composite key), ProductViews
- Local Product Passport: Passports, PassportStamps, Badges, PassportBadges, Challenges, UserChallenges

Two choices follow the written plan instead of the ERD picture: labels use the join table
ProductDiscoveryLabels (the picture shows a single LabelID on Products), and a Review points to one
OrderItem (unique), so a purchased item can be reviewed once.

## 3c. How to demo the new features

1. Use "Shopping as" in the navbar (top right) to pick Maria or Juan. Guest = not signed in.
2. Products > Details logs a ProductView (UserID is empty for Guest). Add to Cart from the Details page.
3. Cart > Checkout: pick an address and a payment method. This creates an Order, OrderItems and a Payment,
   lowers stock, and marks the cart CheckedOut (a new Active cart is allowed afterwards).
4. Passport: the first purchase from a region gives a stamp. Badges that are not a challenge reward are
   earned automatically at their RequiredStamps. Join a challenge on the Passport page; it completes when you
   have bought a matching Region/Category product (a challenge with neither, like "Collect 3 regions",
   completes at its reward badge's RequiredStamps) and awards its badge.
5. Orders > Details > Write a review (one per item). Reviews show on the Product details page.
6. Products > Create/Edit has a Region dropdown and discovery-label checkboxes. The Region filter now uses Product.RegionID.

## 4. Things you should be able to explain

- Code-First: the database is generated from the C# classes using migrations.
- Foreign keys: `Product.SellerID` plus the `Seller` navigation property.
- `Include(...)`: loads related rows (Seller, Region, Category) so the views can display their names.
- `DeleteBehavior.Restrict`: why deleting a Region with Sellers shows a message instead of crashing.
- `[ValidateAntiForgeryToken]`: protects POST forms.
- Alternate key + composite foreign key: `PassportStamp (ProductID, RegionID)` must match a row in Products,
  so a stamp can never say a product comes from the wrong region.
- Filtered unique index: `Carts.UserID` is unique only where `Status = 'Active'` (one active cart per user).
- Many-to-many with a join table: Products and DiscoveryLabels through ProductDiscoveryLabels.
- The Products filters: query string values (search, regionId, categoryId, minPrice, maxPrice) build a LINQ query.

## 5. Scope notes

- Full CRUD: Regions, Categories, Sellers, Products, Users.
- Working flows: Cart and checkout, Orders, Addresses (add/delete), Reviews, Passport (stamps, badges, challenges), view logging.
- No CRUD screens for DiscoveryLabels, Badges and Challenges; they are seeded and read-only in the app.
- There is no real login. "Shopping as" in the navbar stores the chosen user in a cookie (fine for a lab demo).
- Sample user passwords are `Password123` (stored as a SHA-256 hash, fine for a lab).
- Sample users: Maria Santos and Juan Dela Cruz (Customers); Ana Reyes, Ben Lim, Carla Tan (Sellers, each owns two seller accounts).
