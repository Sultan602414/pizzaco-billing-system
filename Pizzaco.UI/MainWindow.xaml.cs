using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Pizzaco.Core;
using Pizzaco.Services;
using Pizzaco.UI.Services;
using System.Windows.Media;

namespace Pizzaco.UI
{
    public partial class MainWindow : Window
    {
        private readonly MenuService _menuService;
        private readonly BillingService _billingService;
        private DispatcherTimer _timer;

        public ObservableCollection<Pizzaco.Core.MenuItem> DisplayMenuItems { get; set; }
        public ObservableCollection<DisplayBillItem> CurrentBillItems { get; set; }
        public ObservableCollection<CategoryViewModel> CategoryNavItems { get; set; }

        private Bill? _currentGeneratedBill;
        private string _currentCategory = "All";

        public MainWindow()
        {
            _menuService = new MenuService();
            _billingService = new BillingService();

            DisplayMenuItems = new ObservableCollection<Pizzaco.Core.MenuItem>();
            CurrentBillItems = new ObservableCollection<DisplayBillItem>();
            CategoryNavItems = new ObservableCollection<CategoryViewModel>();

            InitializeComponent();

            MenuGrid.ItemsSource = DisplayMenuItems;
            BillItemsGrid.ItemsSource = CurrentBillItems;
            CategoryNavbar.ItemsSource = CategoryNavItems;

            InitializeData();

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += (s, e) => DateTimeText.Text = DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss tt");
            _timer.Start();
            DateTimeText.Text = DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss tt");
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateDailySummary();
        }

        private void InitializeData()
        {
            try
            {
                using (var context = new Pizzaco.Data.PizzacoDbContext())
                {
                    context.Database.EnsureCreated();
                }

                LoadCategories();
                LoadMenuItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing database: {ex.Message}", "Error");
            }
        }

        private void LoadCategories()
        {
            var categories = _menuService.GetCategories();
            CategoryNavItems.Clear();
            foreach (var cat in categories)
            {
                CategoryNavItems.Add(new CategoryViewModel { Name = cat, IsActive = cat == "All" });
            }
            _currentCategory = "All";
        }

        private void LoadMenuItems(string searchTerm = "", string category = "All")
        {
            DisplayMenuItems.Clear();
            var items = _menuService.SearchMenuItems(searchTerm, category);
            foreach (var item in items)
            {
                DisplayMenuItems.Add(item);
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!IsLoaded) return;

            string search = SearchBox.Text;
            if (search == "Search menu items..." || string.IsNullOrWhiteSpace(search)) 
                search = "";

            LoadMenuItems(search, _currentCategory);
        }

        private void SearchBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (SearchBox.Text == "Search menu items...")
            {
                SearchBox.Text = "";
                SearchBox.Foreground = new SolidColorBrush(Color.FromRgb(31, 41, 55)); // #1F2937
            }
        }

        private void CategoryNavButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is CategoryViewModel catVm)
            {
                _currentCategory = catVm.Name;
                
                // Update bindings
                foreach(var c in CategoryNavItems) 
                {
                    c.IsActive = (c.Name == _currentCategory);
                }

                string search = SearchBox.Text == "Search menu items..." ? "" : SearchBox.Text;
                LoadMenuItems(search, _currentCategory);
            }
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is Pizzaco.Core.MenuItem item)
            {
                AddOrUpdateBillItem(item);
            }
        }

        private void AddOrUpdateBillItem(Pizzaco.Core.MenuItem menuItem)
        {
            ResetIfGenerated();

            var existingItem = CurrentBillItems.FirstOrDefault(b => b.MenuItemId == menuItem.Id);
            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                CurrentBillItems.Add(new DisplayBillItem
                {
                    MenuItemId = menuItem.Id,
                    Name = menuItem.Name,
                    Price = menuItem.Price,
                    Quantity = 1
                });
            }
            UpdateTotals();
        }

        private void IncreaseQty_Click(object sender, RoutedEventArgs e)
        {
            if (BillItemsGrid.SelectedItem is DisplayBillItem item)
            {
                ResetIfGenerated();
                item.Quantity++;
                UpdateTotals();
            }
        }

        private void DecreaseQty_Click(object sender, RoutedEventArgs e)
        {
            if (BillItemsGrid.SelectedItem is DisplayBillItem item)
            {
                ResetIfGenerated();
                if (item.Quantity > 1)
                {
                    item.Quantity--;
                }
                else
                {
                    CurrentBillItems.Remove(item);
                }
                UpdateTotals();
            }
        }

        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            if (BillItemsGrid.SelectedItem is DisplayBillItem item)
            {
                ResetIfGenerated();
                CurrentBillItems.Remove(item);
                UpdateTotals();
            }
        }

        private void UpdateTotals()
        {
            decimal subtotal = CurrentBillItems.Sum(i => i.Subtotal);
            decimal tax = subtotal * 0.16m; // 16% tax (GST)
            decimal total = subtotal + tax;

            SubtotalText.Text = $"Rs. {subtotal:0.00}";
            TaxText.Text = $"Rs. {tax:0.00}";
            TotalText.Text = $"Rs. {total:0.00}";

            BillItemsGrid.Items.Refresh();
        }

        private void ClearBill_Click(object sender, RoutedEventArgs e)
        {
            ClearBill();
        }

        private void ClearBill()
        {
            CurrentBillItems.Clear();
            UpdateTotals();
            _currentGeneratedBill = null;
            GeneratedBillNoText.Text = "";
            GeneratedBillNoText.Visibility = Visibility.Collapsed;
            PrintBillBtn.Visibility = Visibility.Collapsed;
            GenerateBillBtn.Visibility = Visibility.Visible;
            BillItemsGrid.IsEnabled = true;
        }

        private void ResetIfGenerated()
        {
            if (_currentGeneratedBill != null)
            {
                _currentGeneratedBill = null;
                GeneratedBillNoText.Text = "";
                GeneratedBillNoText.Visibility = Visibility.Collapsed;
                PrintBillBtn.Visibility = Visibility.Collapsed;
                GenerateBillBtn.Visibility = Visibility.Visible;
                BillItemsGrid.IsEnabled = true;
            }
        }

        private void GenerateBill_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentBillItems.Count == 0)
            {
                MessageBox.Show("Orders list is empty!", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var bill = new Bill();
                foreach (var displayItem in CurrentBillItems)
                {
                    bill.BillItems.Add(new BillItem
                    {
                        MenuItemId = displayItem.MenuItemId,
                        ItemName = displayItem.Name,
                        Quantity = displayItem.Quantity,
                        Price = displayItem.Price
                    });
                }
                
                bill.TotalAmount = CurrentBillItems.Sum(i => i.Subtotal) * 1.16m; // 16% tax added

                _currentGeneratedBill = _billingService.SaveBill(bill);

                foreach (var bit in _currentGeneratedBill.BillItems)
                {
                    var disp = CurrentBillItems.First(d => d.MenuItemId == bit.MenuItemId);
                    bit.MenuItem = new Pizzaco.Core.MenuItem { Name = disp.Name, Price = disp.Price };
                }

                GeneratedBillNoText.Text = $"Bill No: {_currentGeneratedBill.BillNumber}";
                GeneratedBillNoText.Visibility = Visibility.Visible;
                
                GenerateBillBtn.Visibility = Visibility.Collapsed;
                PrintBillBtn.Visibility = Visibility.Visible;
                BillItemsGrid.IsEnabled = false;

                // Update Daily Summary instantly!
                UpdateDailySummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating bill: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PrintBill_Click(object sender, RoutedEventArgs e)
        {
            if (_currentGeneratedBill == null) return;

            try
            {
                PrinterService.PrintReceipt(_currentGeneratedBill);
                MessageBox.Show("Printing completed.", "Success");
                ClearBill(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error printing bill: {ex.Message}", "Print Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OpenOrderHistory_Click(object sender, RoutedEventArgs e)
        {
            var orderHistoryWindow = new OrderHistoryWindow();
            orderHistoryWindow.Owner = this;
            orderHistoryWindow.ShowDialog();
        }

        public void UpdateDailySummary()
        {
            var summary = _billingService.GetDailySummary(DateTime.Now);
            HeaderOrdersText.Text = summary.orders.ToString();
            HeaderRevenueText.Text = $"Rs. {summary.revenue:0.00}";
            HeaderItemsText.Text = summary.itemsSold.ToString();
        }
    }

    public class DisplayBillItem : INotifyPropertyChanged
    {
        public int MenuItemId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }

        private int _quantity;
        public int Quantity
        {
            get => _quantity;
            set
            {
                _quantity = value;
                OnPropertyChanged(nameof(Quantity));
                OnPropertyChanged(nameof(Subtotal));
            }
        }

        public decimal Subtotal => Price * Quantity;

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class CategoryViewModel : INotifyPropertyChanged
    {
        public string Name { get; set; } = string.Empty;

        private bool _isActive;
        public bool IsActive
        {
            get => _isActive;
            set
            {
                _isActive = value;
                OnPropertyChanged(nameof(IsActive));
                OnPropertyChanged(nameof(BackgroundColor));
                OnPropertyChanged(nameof(ForegroundColor));
            }
        }

        public Brush BackgroundColor => IsActive ? (SolidColorBrush)new BrushConverter().ConvertFrom("#2563EB")! : (SolidColorBrush)new BrushConverter().ConvertFrom("#E5E7EB")!;
        public Brush ForegroundColor => IsActive ? Brushes.White : (SolidColorBrush)new BrushConverter().ConvertFrom("#374151")!;

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}