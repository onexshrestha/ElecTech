# ElecTech – ASP.NET Core MVC + MySQL

This is the first MVC conversion of the supplied ElecTech HTML/CSS/JavaScript prototype. The original `style.css` is retained and used by the Razor views.

## Requirements
- .NET 8 SDK
- MySQL Server 8.x
- Visual Studio 2022 (ASP.NET and web development workload) or VS Code

## 1. Configure MySQL
1. Start MySQL Server.
2. In MySQL Workbench, run `CREATE DATABASE electech_db;`.
3. Open `appsettings.json` and replace `YOUR_MYSQL_PASSWORD` with your MySQL password.
4. On first run, EF Core `EnsureCreated` creates the tables and the application inserts the prototype products/categories.

For a production or long-lived project, use EF Core migrations instead of `EnsureCreated`.

## 2. Run
From the folder containing `ElecTech.csproj`:
```powershell
dotnet restore
dotnet run
```
Open the localhost URL printed in the terminal.

## 3. Main features in this first backend version
- Products and categories are stored in MySQL.
- Search, category filtering, brand filtering, maximum-price filtering and sorting.
- Product detail pages, same-category recommendations, wishlist and side-by-side comparison (up to three products).
- Session-based shopping cart with quantity updates and stock checks.
- ASP.NET Core Identity registration, login and logout.
- Checkout and Cash on Delivery order placement.
- Order history and customer-only order tracking.
- Admin dashboard, product CRUD and order-status management (Admin role protected).

## 4. Create an administrator
1. Register a normal account through the website.
2. Open MySQL Workbench and select `electech_db`.
3. Find the new user's `Id` in `AspNetUsers`.
4. Find the Admin role ID in `AspNetRoles`.
5. Insert the role assignment (replace both values):
```sql
INSERT INTO AspNetUserRoles (UserId, RoleId)
VALUES ('USER_ID_FROM_AspNetUsers', 'ADMIN_ROLE_ID_FROM_AspNetRoles');
```
6. Sign out and sign back in. The Admin controller is protected by `[Authorize(Roles = "Admin")]`.

Do not expose an admin registration form to the public.

## 5. Important notes / next development work
- Currency is currently represented in USD to match the original prototype; decide whether to switch to NPR before final submission.
- Checkout currently supports Cash on Delivery. A real payment gateway needs merchant credentials, callback verification and test-mode validation; do not store card details in this application.
- Google Analytics 4 is not activated because it requires your own Measurement ID. Add the official GA4 tag only after creating a property and obtaining the ID.
- The current recommendation logic is a simple content/category-based recommendation (same category, highest rating); it is suitable as a basic academic recommendation demonstration.
- Wishlist is session-based and compare selections are browser-local; they are not synchronized across devices or user accounts.
- This environment does not include the .NET SDK or a MySQL server, so the project could not be compiled or run here. Run the commands above on your Windows development machine and share any build/runtime error for correction.
