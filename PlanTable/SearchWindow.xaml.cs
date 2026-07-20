using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using PlanTable.Models;

namespace PlanTable
{
    public partial class SearchWindow : Window
    {
        public List<Order> SelectedOrders => GetSelected<Order>(ProductionOrdersList);
        public List<Item> SelectedItems => GetSelected<Item>(ItemsList);

        private List<Order> _allOrders;
        private List<Item> _allItems;

        public SearchWindow(List<Order> allOrders, List<Item> allItems,
                           List<Order> selectedOrders = null, List<Item> selectedItems = null)
        {
            InitializeComponent();

            _allOrders = allOrders ?? new List<Order>();
            _allItems = allItems ?? new List<Item>();

            ProductionOrdersList.ItemsSource = _allOrders;
            ItemsList.ItemsSource = _allItems;

            if (selectedOrders != null)
            {
                foreach (var order in selectedOrders)
                    ProductionOrdersList.SelectedItems.Add(order);
            }

            if (selectedItems != null)
            {
                foreach (var item in selectedItems)
                    ItemsList.SelectedItems.Add(item);
            }

            UpdateSelectedText();
        }

        private List<T> GetSelected<T>(ListBox listBox) where T : class
        {
            return listBox.SelectedItems.Cast<T>().ToList();
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var searchText = SearchTextBox.Text?.Trim().ToLower() ?? "";
            var selectedOrderIds = SelectedOrders.Select(o => o.OrderID).ToHashSet();
            var selectedItemIds = SelectedItems.Select(i => i.ItemID).ToHashSet();

            if (string.IsNullOrEmpty(searchText))
            {
                ProductionOrdersList.ItemsSource = _allOrders;
                ItemsList.ItemsSource = _allItems;
            }
            else
            {
                ProductionOrdersList.ItemsSource = _allOrders
                    .Where(x => x.OrderName?.ToLower().Contains(searchText) == true).ToList();
                ItemsList.ItemsSource = _allItems
                    .Where(x => x.ItemFullName?.ToLower().Contains(searchText) == true).ToList();
            }

            // Восстанавливаем выделение по ID (если объекты равны, можно просто по ссылкам)
            RestoreSelection(ProductionOrdersList, _allOrders, selectedOrderIds, o => o.OrderID);
            RestoreSelection(ItemsList, _allItems, selectedItemIds, i => i.ItemID);

            UpdateSelectedText();
        }

        private void RestoreSelection<T>(ListBox listBox, List<T> fullSource, HashSet<int> selectedIds, Func<T, int> idSelector)
        {
            listBox.SelectedItems.Clear();
            if (selectedIds == null || !selectedIds.Any()) return;

            var currentItems = listBox.ItemsSource as List<T>;
            if (currentItems == null) return;

            foreach (var item in currentItems)
            {
                if (selectedIds.Contains(idSelector(item)))
                    listBox.SelectedItems.Add(item);
            }
        }

        private void UpdateSelectedText()
        {
            var parts = new List<string>();

            var selectedOrders = SelectedOrders;
            if (selectedOrders.Any())
                parts.Add($"{selectedOrders.Count} зак.");

            var selectedItems = SelectedItems;
            if (selectedItems.Any())
                parts.Add($"{selectedItems.Count} изд.");

            SelectedText.Text = parts.Any() ? string.Join(" | ", parts) : "Ничего не выбрано";
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            ProductionOrdersList.SelectedItems.Clear();
            ItemsList.SelectedItems.Clear();
            UpdateSelectedText();
        }

        private void ApplyButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}