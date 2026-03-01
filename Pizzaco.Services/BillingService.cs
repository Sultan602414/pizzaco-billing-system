using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Pizzaco.Core;
using Pizzaco.Data;

namespace Pizzaco.Services
{
    public class BillingService
    {
        public Bill SaveBill(Bill bill)
        {
            using var context = new PizzacoDbContext();
            
            // Assign a unique bill number
            var nextId = 1;
            if (context.Bills.Any())
            {
                nextId = context.Bills.Max(b => b.Id) + 1;
            }
            bill.BillNumber = $"ORD-{DateTime.Now.ToString("yyMMdd")}-{nextId:D4}";
            bill.Date = DateTime.Now;

            foreach (var item in bill.BillItems)
            {
                item.MenuItem = null; // Do not attach menu items to avoid trying to re-insert them
            }

            context.Bills.Add(bill);
            context.SaveChanges();
            
            return bill;
        }

        public (int orders, decimal revenue, int itemsSold) GetDailySummary(DateTime date)
        {
            using var context = new PizzacoDbContext();
            
            var dailyBills = context.Bills
                .Include(b => b.BillItems)
                .Where(b => b.Date.Date == date.Date)
                .ToList();

            int orders = dailyBills.Count;
            decimal revenue = dailyBills.Sum(b => b.TotalAmount);
            int itemsSold = dailyBills.SelectMany(b => b.BillItems).Sum(i => i.Quantity);

            return (orders, revenue, itemsSold);
        }

        public List<Bill> GetOrderHistory(DateTime startDate, DateTime endDate)
        {
            using var context = new PizzacoDbContext();
            return context.Bills
                .Include(b => b.BillItems)
                .Where(b => b.Date.Date >= startDate.Date && b.Date.Date <= endDate.Date)
                .OrderByDescending(b => b.Date)
                .ToList();
        }
    }
}
