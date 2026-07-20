using PlanTable.Helper;
using PlanTable.Models;
using PlanTable.Services;
using System;
using System.Collections;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PlanTable
{
    public partial class PlanControl : UserControl
    {
        private PlanVM _vm;

        public PlanControl(Hashtable inp)
        {
            try
            {
                InitializeComponent();
                var repository = new PlanRepository(inp["ConnectionString"].ToString());
                _vm = new PlanVM(repository);
                DataContext = _vm;

                _vm.ColumnsChanged += (s, e) => ColumnBuilder.BuildColumns(MainDataGrid, _vm);
                ColumnBuilder.BuildColumns(MainDataGrid, _vm);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OpenSearchButton_Click(object sender, RoutedEventArgs e)
        {
            if (_vm == null) return;

            var searchWindow = new SearchWindow(
                _vm.AllOrders.ToList(),
                _vm.AllItems.ToList(),
                _vm.SelectedOrders.ToList(),
                _vm.SelectedItems.ToList()
            );

            if (searchWindow.ShowDialog() == true)
            {
                _vm.SelectedOrders = new System.Collections.ObjectModel.ObservableCollection<Order>(searchWindow.SelectedOrders);
                _vm.SelectedItems = new System.Collections.ObjectModel.ObservableCollection<Item>(searchWindow.SelectedItems);
                _vm.ApplyFilters();
            }
        }
    }
}