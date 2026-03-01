using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using Pizzaco.Core;

namespace Pizzaco.UI.Services
{
    public class PrinterService
    {
        public static void PrintReceipt(Bill bill, string printerName = "")
        {
            PrintDocument printDocument = new PrintDocument();
            
            if (!string.IsNullOrEmpty(printerName))
            {
                printDocument.PrinterSettings.PrinterName = printerName;
            }

            printDocument.PrintPage += (sender, e) => PrintPageHandler(sender, e, bill);
            printDocument.Print();
        }

        private static void PrintPageHandler(object sender, PrintPageEventArgs e, Bill bill)
        {
            Graphics graphics = e.Graphics!;
            Font headerFont = new Font("Courier New", 14, FontStyle.Bold);
            Font regularFont = new Font("Courier New", 10, FontStyle.Regular);
            Font boldFont = new Font("Courier New", 10, FontStyle.Bold);

            float startX = 10;
            float startY = 10;
            float lineSpacing = 15;
            float yPos = startY;

            // Header
            graphics.DrawString("--------------------------------", regularFont, Brushes.Black, startX, yPos);
            yPos += lineSpacing;
            graphics.DrawString("           Pizzaco              ", headerFont, Brushes.Black, startX, yPos);
            yPos += headerFont.Height;
            graphics.DrawString("   Restaurant Billing System    ", regularFont, Brushes.Black, startX, yPos);
            yPos += lineSpacing;
            graphics.DrawString("--------------------------------", regularFont, Brushes.Black, startX, yPos);
            yPos += lineSpacing;

            // Bill Info
            graphics.DrawString($"Bill No: {bill.BillNumber}", regularFont, Brushes.Black, startX, yPos);
            yPos += lineSpacing;
            graphics.DrawString($"Date: {bill.Date:yyyy-MM-dd HH:mm}", regularFont, Brushes.Black, startX, yPos);
            yPos += lineSpacing * 2;

            // Items
            graphics.DrawString("Items:", boldFont, Brushes.Black, startX, yPos);
            yPos += lineSpacing;

            foreach (var item in bill.BillItems)
            {
                string namePart = item.MenuItem?.Name ?? "Item";
                if (namePart.Length > 15) namePart = namePart.Substring(0, 15);
                
                string line = $"{namePart,-15} {item.Quantity,2} {(item.Price * item.Quantity),8:0.00}";
                graphics.DrawString(line, regularFont, Brushes.Black, startX, yPos);
                yPos += lineSpacing;
            }

            yPos += lineSpacing;
            graphics.DrawString("--------------------------------", regularFont, Brushes.Black, startX, yPos);
            yPos += lineSpacing;

            graphics.DrawString($"Total:    Rs. {bill.TotalAmount,8:0.00}", boldFont, Brushes.Black, startX, yPos);
            yPos += lineSpacing;

            graphics.DrawString("--------------------------------", regularFont, Brushes.Black, startX, yPos);
            yPos += lineSpacing;
            graphics.DrawString("          Thank you!            ", regularFont, Brushes.Black, startX, yPos);
            yPos += lineSpacing;
            graphics.DrawString("--------------------------------", regularFont, Brushes.Black, startX, yPos);
        }
    }
}
