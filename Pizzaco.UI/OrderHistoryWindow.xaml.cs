using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Pizzaco.Core;
using Pizzaco.Services;
using Pizzaco.UI.Services;

namespace Pizzaco.UI
{
    public partial class OrderHistoryWindow : Window
    {
        private BillingService _billingService;
        public ObservableCollection<OrderHistoryViewModel> OrdersList { get; set; }

        public OrderHistoryWindow()
        {
            InitializeComponent();
            _billingService = new BillingService();
            OrdersList = new ObservableCollection<OrderHistoryViewModel>();
            OrdersGrid.ItemsSource = OrdersList;
            
            LoadOrders(DateTime.Now);
        }

        private void LoadOrders(DateTime date)
        {
            OrdersList.Clear();
            var bills = _billingService.GetOrderHistory(date, date);
            
            foreach (var bill in bills)
            {
                OrdersList.Add(new OrderHistoryViewModel
                {
                    OriginalBill = bill,
                    BillNumber = bill.BillNumber,
                    Date = bill.Date,
                    ItemsCount = bill.BillItems.Sum(i => i.Quantity),
                    TotalAmount = bill.TotalAmount
                });
            }
        }

        private void FilterToday_Click(object sender, RoutedEventArgs e)
        {
            CustomDatePicker.SelectedDate = null;
            LoadOrders(DateTime.Now);
        }

        private void FilterYesterday_Click(object sender, RoutedEventArgs e)
        {
            CustomDatePicker.SelectedDate = null;
            LoadOrders(DateTime.Now.AddDays(-1));
        }

        private void CustomDatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CustomDatePicker.SelectedDate.HasValue)
            {
                LoadOrders(CustomDatePicker.SelectedDate.Value);
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            var date = CustomDatePicker.SelectedDate ?? DateTime.Now;
            LoadOrders(date);
        }
        
        private void ViewBill_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is OrderHistoryViewModel svm)
            {
                var bill = svm.OriginalBill;
                string details = $"Bill No: {bill.BillNumber}\nDate: {bill.Date}\n\nItems:\n";
                foreach(var item in bill.BillItems)
                {
                    details += $"- {item.ItemName} x{item.Quantity} @ Rs. {item.Price}\n";
                }
                details += $"\nTotal: Rs. {bill.TotalAmount:0.00}";
                
                MessageBox.Show(details, "Bill Details", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void PrintBill_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is OrderHistoryViewModel svm)
            {
                var bill = svm.OriginalBill;
                try
                {
                    // Prepare names for the receipt printer backward compatibility if null
                    foreach(var item in bill.BillItems)
                    {
                        if(item.MenuItem == null)
                        {
                            item.MenuItem = new Pizzaco.Core.MenuItem { Name = item.ItemName, Price = item.Price };
                        }
                    }

                    PrinterService.PrintReceipt(bill);
                    MessageBox.Show($"Bill {bill.BillNumber} reprinted successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error printing bill: {ex.Message}", "Print Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }

    public class OrderHistoryViewModel
    {
        public Bill OriginalBill { get; set; } = null!;
        public string BillNumber { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public int ItemsCount { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
