# AgriMeds 🌾

AgriMeds is a comprehensive e-commerce and inventory management web application tailored for agricultural supplies, medicines, and fertilizers. Built using ASP.NET Web Forms, C#, and Entity Framework, it provides farmers and agricultural retailers with a structured platform to buy, sell, and manage vital agricultural resources.

---

## 🌟 Key Features

### 🛒 E-Commerce & Customer Journey
- **Product Catalog & Search**: Browse agricultural products categorized by types (such as fertilizers, pesticides, seeds, growth promoters, etc.) with search functionality.
- **Detailed Product Specifications**: Comprehensive details, images, pricing, and application instructions for each agricultural product.
- **Shopping Cart & Checkout**: Interactive shopping cart with persistent item tracking and an order summary dashboard.
- **Payment Gateway Integration**: Secure checkout and payment processing system.
- **Order Tracking**: Customer order histories showing current shipment and fulfillment statuses.

### 🛡️ Admin & Store Management
- **Centralized Admin Dashboard**: High-level statistical summaries of total orders, revenue, inventory levels, and customer registrations.
- **Inventory Control**: Add, edit, or remove products, manage stock levels, and update descriptions/images.
- **Order Management**: Fulfill customer orders and update shipping states.
- **Analytics & Reporting**: Generates automated business reports utilizing Crystal Reports:
  - Customer Reports
  - Inventory Status Reports
  - Sales & Revenue Reports
  - Order Status Reports
  - Payment Logs

---

## 💻 Technology Stack

- **Frontend**: ASP.NET Web Forms, HTML5, CSS3, Bootstrap 3 (Theming & Responsive Grid), JavaScript/jQuery.
- **Backend Logic**: C# (.NET Framework 4.5.2).
- **Data Access Layer**: Entity Framework 6 / ADO.NET (SQL Client).
- **Database**: Microsoft SQL Server LocalDB (`.mdf` primary data file).
- **Reporting Engine**: Crystal Reports.

---

## 📂 Project Structure

```text
AgriMeds/
│
├── AgriMeds/                      # Main ASP.NET Application Folder
│   ├── App_Data/                  # Local SQL Server MDF Database files
│   ├── App_Start/                 # Route & Bundle configurations
│   ├── Content/                   # CSS and Bootstrap stylesheets
│   ├── images/                    # Product and UI images
│   ├── Models/                    # Entity Framework models & schemas
│   ├── Report/                    # Crystal Reports definition files (.rpt)
│   ├── Scripts/                   # JavaScript & jQuery libraries
│   ├── Web.config                 # Main application configurations
│   └── *.aspx                     # ASP.NET Web Forms pages and code-behinds
│
├── AgriMeds.sln                   # Visual Studio Solution File
└── .gitignore                     # Git ignore rules for .NET
```

---

## ⚙️ Setup and Installation

### Prerequisites
- **Visual Studio** (2015 or later with "ASP.NET and web development" workload enabled).
- **.NET Framework 4.5.2** SDK.
- **SQL Server Express LocalDB** (included by default in Visual Studio).
- **SAP Crystal Reports runtime** for Visual Studio (required to run report generation pages).

### Step-by-Step Guide
1. **Clone the Repository**:
   ```bash
   git clone https://github.com/Paras2611/AgriMedsWebApp.git
   cd AgriMedsWebApp
   ```
2. **Open in Visual Studio**:
   Open `AgriMeds.sln` inside Visual Studio.
3. **Restore NuGet Packages**:
   Visual Studio should automatically restore missing packages. If not, open the **Package Manager Console** and run:
   ```powershell
   Update-Package -Reinstall
   ```
4. **Database Configuration**:
   The application uses an attached SQL database file located at `AgriMeds/App_Data/AgriMedsDatabase.mdf`. The connection string is pre-configured in `Web.config` using LocalDB:
   ```xml
   <connectionStrings>
     <add name="AgriMedsDatabaseEntities" 
          connectionString="metadata=res://*/Models.AgriMedsModel.csdl|...;provider=System.Data.SqlClient;provider connection string=&quot;data source=(LocalDB)\MSSQLLocalDB;attachdbfilename=|DataDirectory|\AgriMedsDatabase.mdf;integrated security=True;MultipleActiveResultSets=True;App=EntityFramework&quot;" 
          providerName="System.Data.EntityClient" />
   </connectionStrings>
   ```
5. **Run the Application**:
   Press `F5` or click **Start** in Visual Studio to build and launch the application in your local browser.
