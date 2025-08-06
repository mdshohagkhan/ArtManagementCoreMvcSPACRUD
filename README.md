# ArtManagementCoreMvcSPACRUD 🎨

A Single Page Application (SPA) built using **ASP.NET Core MVC** that manages art sales. The app includes full **CRUD operations**, dynamic partial views, image uploads, and sale detail management — all with clean MVC structure and Entity Framework Core.

---

## 🚀 Features

- 🔄 Full CRUD operations for Sales
- 🧾 Add multiple art sale items per invoice
- 🧍 Manage customer types (dropdown)
- 🖼️ Image upload for customer profiles
- 📦 Entity Framework Core for database access
- ⚡ Partial views for smooth SPA-like UX
- 🧹 Clean MVC structure and ViewModel usage

---

## 🧰 Tech Stack

- ASP.NET Core MVC (.NET 6 or later)
- Entity Framework Core
- SQL Server (or localdb)
- Bootstrap (for UI)
- jQuery (for AJAX & partial views)
- Visual Studio / VS Code

---

## 📁 Project Structure

```text
├── Controllers/
│   └── SalesController.cs
├── Models/
│   ├── Sale.cs
│   ├── SaleDetaile.cs
│   ├── CustomerType.cs
│   └── ViewModel/
│       └── SaleViewModel.cs
├── Views/
│   ├── Sales/
│   │   ├── Index.cshtml
│   │   ├── _createSalePartial.cshtml
│   │   └── _editSalePartial.cshtml
├── wwwroot/
│   └── images/
├── appsettings.json
├── Program.cs / Startup.cs
└── README.md
1. Clone the repository
bash
Copy code
git clone https://github.com/mdshohagkhan/ArtManagementCoreMvcSPACRUD.git
cd ArtManagementCoreMvcSPACRUD
2. Update database connection string
Edit appsettings.json:

json
Copy code
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=ArtDb;Trusted_Connection=True;"
}
3. Apply migrations and update the database
bash
Copy code
dotnet ef database update
If EF Core tools are not installed:

bash
Copy code
dotnet tool install --global dotnet-ef
4. Run the project
bash
Copy code
dotnet run
Visit: http://localhost:5000 or https://localhost:5001

📝 Notes
Images are saved to wwwroot/images/ folder.

If no image is uploaded, noimage.jpg is used.

All sales include multiple sale items via the SaleDetailes list.

Partial views (_createSalePartial and _editSalePartial) are used to dynamically update content without full-page reloads.

🔒 Possible Improvements
✅ Authentication & Authorization

📊 Dashboard and reporting for sales

🌍 Multi-language support (localization)

🧪 Unit & Integration Testing

☁️ Deployment to Azure or Docker

🤝 Contributing
Feel free to fork the repository and submit pull requests. For significant changes, please open an issue to discuss what you'd like to improve or change.