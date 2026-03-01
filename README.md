# Pizzaco Restaurant Billing System

This is a modern, fast, and user-friendly Desktop POS application for a restaurant named "Pizzaco", utilizing a Clean Architecture approach.

## Technology Stack

- **Frontend**: C# with WPF (.NET 8)
- **Backend / Services**: C# Class Libraries
- **Database**: SQLite & Entity Framework Core
- **Printing**: `System.Drawing.Common` used for POS Thermal Printer support

## Application Architecture

The system is separated into three main layers:
1. `Pizzaco.Core`: Contains the domain models (MenuItem, Bill, BillItem).
2. `Pizzaco.Data`: Contains the Data Access Layer with Entity Framework Core DbContext. Uses SQLite for portability.
3. `Pizzaco.Services`: Contains the business logic operations (Billing processing, Menu/Category data retrieval).
4. `Pizzaco.UI`: Contains the Windows Presentation Foundation (WPF) GUI and the Printer integration `PrinterService`.

## Features
- **Grid Menu Layout**: View and select items seamlessly.
- **Dynamic Bill Calculation**: Easily add/remove items, manage quantities, and instantly view tax/subtotal.
- **Bill Generation**: Auto-generates unique `ORD-` format receipts and persists them to the local database.
- **Thermal Print Receipt**: Fully handles standard 80mm thermal printers natively through the Windows Spooler (`System.Drawing.PrinterSettings`).

## Setup Instructions

1. **Prerequisites**: Ensure you have [.NET 8 SDK](https://dotnet.microsoft.com/download) installed.
2. **Build the Application**: Open your terminal in the `Pizzaco` root directory and execute:
   ```bash
   dotnet build
   ```
3. **Run the application**:
   ```bash
   dotnet run --project Pizzaco.UI
   ```
   *(Note: The `pizzaco.db` SQLite database will be created automatically upon the first run in the app's directory. Seed data like pizza/burgers is pre-inserted automatically.)*

4. **Printer Configuration**: The application hooks directly to your default Windows Printer driver. Make sure your local default thermal printer is configured or modify the parameters in `PrinterService.cs` directly.
