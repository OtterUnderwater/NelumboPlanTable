using PlanTable.Models;
using System;
using System.Globalization;
using System.Windows.Data;

namespace PlanTable.Helper
{
    /// <summary>
    /// Конвертер: принимает PlanData и OrderID (параметр),
    /// возвращает CellData или null.
    /// </summary>
    public class PlanDataToCellDataConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length < 2) return null;
            if (!(values[0] is PlanData plan)) return null;
            if (!(values[1] is int orderId)) return null;

            // Если этап принадлежит этому заказу — возвращаем данные, иначе null
            if (plan.OrderID != orderId) return null;

            return new CellData(plan);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Данные для отображения в ячейке (проценты, статус, просрочка)
    /// </summary>
    public class CellData
    {
        public string StatusName { get; }
        public DateTime? PlanEndTime { get; }
        public double PercentWorkshop { get; }
        public double PercentStock { get; }
        public double PercentDeficit { get; }
        public bool IsOverdue { get; }

        public CellData(PlanData plan)
        {
            StatusName = plan.StatusName;
            PlanEndTime = plan.PlanEndTime;
            PercentWorkshop = Math.Round((plan.OutQty) * 100, 1);
            PercentStock = Math.Round((plan.FixQty) * 100, 1);
            PercentDeficit = Math.Round((plan.NotOutQty) * 100, 1);
            IsOverdue = plan.PlanEndTime < DateTime.Today && plan.StatusName != "Готово";
        }
    }
}