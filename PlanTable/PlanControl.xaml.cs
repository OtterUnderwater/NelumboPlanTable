using PlanTable.Helper;
using PlanTable.Services;
using System;
using System.Collections;
using System.Windows;
using System.Windows.Controls;

namespace PlanTable
{
    public partial class PlanControl : UserControl
    {
        public PlanControl(Hashtable inp)
        {
            try
            {
                InitializeComponent();
                var repository = new PlanRepository(inp["ConnectionString"].ToString());
                var vm = new PlanVM(repository);
                DataContext = vm;

                vm.ColumnsChanged += (s, e) => ColumnBuilder.BuildColumns(MainDataGrid, vm);

                ColumnBuilder.BuildColumns(MainDataGrid, vm);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}