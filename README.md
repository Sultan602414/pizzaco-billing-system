# Pizzaco RESTAURANT BILLING SYSTEM (POS)

Pizzaco is a modern, fast, and highly user-friendly Desktop Point-of-Sale (POS) application for a restaurant named "Pizzaco". Built meticulously using a **Clean Architecture** approach with **C# WPF** and **Entity Framework Core**, it is engineered for premium user experience and efficient daily operations.

## 🚀 Key Features

### 🌟 Premium Aesthetics & UX Design
- **Modern Light Theme**: Built using a sleek `#F4F6F8` background with crisp white cards, exact typography, and sharp dynamic blues (`#2563EB`).
- **Smooth Animations**: Items and UI elements scale smoothly on hover, featuring exact box-shadow depth drops that feel incredibly interactive. 
- **Horizontal Category Navbar**: Features a fully horizontal sliding menu of "Pill" styled tabs instantly switching categories (`Pizza`, `Burgers`, `Deals`, etc.) to filter grid items seamlessly.

### 💰 Core POS Processing Engine
- **Grid Menu Layout**: View and select fully parsed items instantly with their live prices.
- **Dynamic Cart Processing**: Quickly adjust quantities intuitively using big `+` and `-` touch-style buttons on your current ticket.
- **Auto GST Tax Integration**: Calculates sub-totals natively and statically enforces the localized 16% Pakistani GST standard dynamically to all total computations before finalized.
- **Thermal Print Receipt Engine**: Fully native `System.Drawing.Common` implementation ready to push finalized check receipts dynamically (bill numbers, localized layouts, itemized histories) natively to standard 80mm thermal receipt printers via the Windows Spooler.

### 📊 Live Daily Sales Tracking & Analytics
- **Live Daily Summary Card**: Always visibly docked at the top right of your POS. Actively auto-calculates total historic checks on the day and gives you a 100% accurate live read on:
  - Total Valid Orders Today
  - Total Individual Items Sold Today
  - **Live Revenue** tracking accurately in your local currency (`Rs. `)

### 📖 Order History Module
- **Searchable Archiving**: Click into the secure `Order History` module to browse all bills. 
- **Filtering**: Live queries instantly let you check `Today`, `Yesterday`, or a `Custom Date` using a date picker.
- **View & Reprint**: Can click any historical transaction locally stored in the SQLite DB to natively popup the entire ticket history, or trigger a hardware `Reprint` without rebuilding tickets manually.

## 💻 Technology Stack

- **Frontend**: C# with WPF (.NET 8.0)
- **Backend / Services**: C# Class Libraries
- **Database**: SQLite & Entity Framework Core
- **Printing API**: `System.Drawing.Common`

## 🏗 Application Architecture

The entire ecosystem follows standard multi-layer paradigms:
1. `Pizzaco.Core`: The central domain models (MenuItem, Bill, BillItem).
2. `Pizzaco.Data`: Contains the exact Data Access Layer and Entity Framework Core DbContext targeting `pizzaco.db`.
3. `Pizzaco.Services`: Highly scalable business logic operations dictating strict UI independence (Billing data retrieval, Menu querying).
4. `Pizzaco.UI`: Contains the Windows Presentation Foundation (WPF) GUI bindings, dynamic view models, visual styles, and the `PrinterService`.

## ⚙️ Setup & Run Instructions

1. **Prerequisites**: Ensure you have [.NET 8 SDK](https://dotnet.microsoft.com/download) installed.
2. **Build the Solution**: Open your terminal in the `Pizzaco` root folder.
   ```bash
   dotnet build
   ```
3. **Launch the POS**:
   ```bash
   dotnet run --project Pizzaco.UI
   ```
   *(Note: The `pizzaco.db` SQLite database automatically creates and seeds itself upon initial execution via EF Core scripts.)*
