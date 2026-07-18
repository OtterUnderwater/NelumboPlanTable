using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Media;

namespace PlanTable.Helper
{
    public static class ColumnBuilder
    {
        public static void BuildColumns(DataGrid grid, PlanVM vm)
        {
            grid.Columns.Clear();

            // 1. Колонка "Этап"
            var stageColumn = new DataGridTextColumn
            {
                Header = "Этап",
                Binding = new Binding("ProdPlanName"),
                IsReadOnly = true,
                Width = 200
            };
            var stageCellStyle = new Style(typeof(DataGridCell));
            stageCellStyle.Setters.Add(new Setter(ToolTipService.ToolTipProperty,
                new Binding("TooltipText")));
            stageColumn.CellStyle = stageCellStyle;
            grid.Columns.Add(stageColumn);

            // 2. Колонки для каждого отображаемого заказа
            foreach (var order in vm.DisplayedOrders)
            {
                var column = new DataGridTemplateColumn
                {
                    Header = order.OrderName,
                    Width = 200,
                    CellTemplate = CreateCellTemplate(order.OrderID)
                };
                grid.Columns.Add(column);
            }
        }

        private static DataTemplate CreateCellTemplate(int orderId)
        {
            var template = new DataTemplate();
            var presenter = new FrameworkElementFactory(typeof(ContentPresenter));

            var multiBinding = new MultiBinding
            {
                Converter = new PlanDataToCellDataConverter()
            };
            multiBinding.Bindings.Add(new Binding());                          // сам PlanData
            multiBinding.Bindings.Add(new Binding { Source = orderId });      // OrderID

            presenter.SetBinding(ContentPresenter.ContentProperty, multiBinding);
            presenter.SetValue(ContentPresenter.ContentTemplateProperty, GetCellDataTemplate());

            template.VisualTree = presenter;
            return template;
        }

        private static DataTemplate GetCellDataTemplate()
        {
            var template = new DataTemplate();

            // Корневой элемент Border – для фона
            var border = new FrameworkElementFactory(typeof(Border));
            border.SetValue(Border.PaddingProperty, new Thickness(2));

            // StackPanel с текстовыми блоками
            var stack = new FrameworkElementFactory(typeof(StackPanel));
            stack.SetValue(StackPanel.OrientationProperty, Orientation.Vertical);

            AddTextBlock(stack, "Цех={0:F0}%", "PercentWorkshop");
            AddTextBlock(stack, "Склад={0:F0}%", "PercentStock");
            AddTextBlock(stack, "Дефицит={0:F0}%", "PercentDeficit");

            border.AppendChild(stack);
            template.VisualTree = border;

            // Стиль для Border
            var style = new Style(typeof(Border));

            // Триггеры статуса (фон)
            style.Triggers.Add(CreateStatusTrigger("Выполнен", Brushes.LightGreen));
            style.Triggers.Add(CreateStatusTrigger("В работе", Brushes.LightYellow));
            style.Triggers.Add(CreateStatusTrigger("План", Brushes.LightBlue));

            // Просрочка – красный текст для всех дочерних элементов
            var overdueTrigger = new DataTrigger
            {
                Binding = new Binding("IsOverdue"),
                Value = true
            };
            overdueTrigger.Setters.Add(new Setter(TextElement.ForegroundProperty, Brushes.Red));
            style.Triggers.Add(overdueTrigger);

            // Если ячейка null – скрываем весь Border
            var nullTrigger = new DataTrigger
            {
                Binding = new Binding("."),
                Value = null
            };
            nullTrigger.Setters.Add(new Setter(Border.VisibilityProperty, Visibility.Collapsed));
            style.Triggers.Add(nullTrigger);

            // Применяем стиль к Border
            border.SetValue(FrameworkElement.StyleProperty, style);

            return template;
        }

        private static void AddTextBlock(FrameworkElementFactory panel, string format, string propertyName)
        {
            var tb = new FrameworkElementFactory(typeof(TextBlock));
            var binding = new Binding(propertyName) { StringFormat = format };
            tb.SetBinding(TextBlock.TextProperty, binding);
            tb.SetValue(TextBlock.MarginProperty, new Thickness(0, 1, 0, 1));
            panel.AppendChild(tb);
        }

        private static DataTrigger CreateStatusTrigger(string statusName, Brush background)
        {
            var trigger = new DataTrigger
            {
                Binding = new Binding("StatusName"),
                Value = statusName
            };
            trigger.Setters.Add(new Setter(Border.BackgroundProperty, background));
            return trigger;
        }
    }
}