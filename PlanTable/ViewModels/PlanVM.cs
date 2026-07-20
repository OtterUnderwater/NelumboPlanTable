using PlanTable.Helper;
using PlanTable.Models;
using PlanTable.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace PlanTable
{
    public class PlanVM : ObservableObject
    {
        #region [Переменные и свойства]      
        private readonly PlanRepository _repository;

        private List<PlanData> _planrows;
        private List<Order> _orders;
        private List<Item> _items;

        private ObservableCollection<Order> _allOrders;
        private ObservableCollection<Item> _allItems;
        private ObservableCollection<Order> _selectedOrders;
        private ObservableCollection<Item> _selectedItems;

        private ObservableCollection<PlanData> _tableRows;
        private List<Order> _displayedOrders;

        public ICommand ApplyFiltersCommand { get; }

        public event EventHandler ColumnsChanged;
        private void RaiseColumnsChanged() => ColumnsChanged?.Invoke(this, EventArgs.Empty);

        public ObservableCollection<Order> AllOrders
        {
            get => _allOrders;
            set { _allOrders = value; OnPropertyChanged(nameof(AllOrders)); }
        }
        public ObservableCollection<Item> AllItems
        {
            get => _allItems;
            set { _allItems = value; OnPropertyChanged(nameof(AllItems)); }
        }
        public ObservableCollection<Order> SelectedOrders
        {
            get => _selectedOrders;
            set { _selectedOrders = value; OnPropertyChanged(nameof(SelectedOrders)); }
        }
        public ObservableCollection<Item> SelectedItems
        {
            get => _selectedItems;
            set { _selectedItems = value; OnPropertyChanged(nameof(SelectedItems)); }
        }
        public List<Order> DisplayedOrders
        {
            get => _displayedOrders;
            set { _displayedOrders = value; OnPropertyChanged(nameof(DisplayedOrders)); }
        }

        public ObservableCollection<PlanData> TableRows
        {
            get => _tableRows;
            set { _tableRows = value; OnPropertyChanged(nameof(TableRows)); }
        }
        #endregion

        public PlanVM(PlanRepository repository)
        {
            _repository = repository;
            (_planrows, _orders, _items) = _repository.GetPlanData();

            AllOrders = new ObservableCollection<Order>(_orders);
            AllItems = new ObservableCollection<Item>(_items);
            SelectedOrders = new ObservableCollection<Order>();
            SelectedItems = new ObservableCollection<Item>();

            ApplyFiltersCommand = new RelayCommand(ApplyFilters);
            ApplyFilters();
        }

        public void ApplyFilters()
        {
            var selectedOrderIds = SelectedOrders.Any() ? SelectedOrders.Select(o => o.OrderID).ToHashSet() : null;
            var selectedItemIds = SelectedItems.Any() ? SelectedItems.Select(i => i.ItemID).ToHashSet() : null;

            var filteredPlanRows = _planrows.Where(p =>
                (selectedOrderIds == null || selectedOrderIds.Contains(p.OrderID)) &&
                (selectedItemIds == null || selectedItemIds.Contains(p.ItemID))
            ).ToList();

            var displayedOrders = _orders.Where(o =>
                (selectedOrderIds == null || selectedOrderIds.Contains(o.OrderID)) &&
                filteredPlanRows.Any(p => p.OrderID == o.OrderID)
            ).ToList();
            DisplayedOrders = displayedOrders;

            TableRows = new ObservableCollection<PlanData>(filteredPlanRows);
            RaiseColumnsChanged();
        }
    }
}