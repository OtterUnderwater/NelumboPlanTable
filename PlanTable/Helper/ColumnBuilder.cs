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
                Width = new DataGridLength(1, DataGridLengthUnitType.Star)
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
                    CellTemplate = CreateCellTemplate(order.OrderID),
                    CellStyle = new Style(typeof(DataGridCell))
                    {
                        Setters = {
                            new Setter(Border.BorderThicknessProperty, new Thickness(0)),
                            new Setter(Border.BorderBrushProperty, Brushes.Transparent)
                        }
                    }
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
            multiBinding.Bindings.Add(new Binding());
            multiBinding.Bindings.Add(new Binding { Source = orderId });

            presenter.SetBinding(ContentPresenter.ContentProperty, multiBinding);
            presenter.SetValue(ContentPresenter.ContentTemplateProperty, GetCellDataTemplate());

            template.VisualTree = presenter;
            return template;
        }

        private static DataTemplate GetCellDataTemplate()
        {
            var template = new DataTemplate();

            var border = new FrameworkElementFactory(typeof(Border));
            border.SetValue(Border.PaddingProperty, new Thickness(2));
            border.SetValue(Border.BorderThicknessProperty, new Thickness(0));

            var stack = new FrameworkElementFactory(typeof(StackPanel));
            stack.SetValue(StackPanel.OrientationProperty, Orientation.Vertical);

            AddTextBlock(stack, "Цех={0:F0}%", "PercentWorkshop");
            AddTextBlock(stack, "Склад={0:F0}%", "PercentStock");
            AddTextBlock(stack, "Дефицит={0:F0}%", "PercentDeficit");

            border.AppendChild(stack);
            template.VisualTree = border;

            var style = new Style(typeof(Border));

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

            var nullTrigger = new DataTrigger
            {
                Binding = new Binding("."),
                Value = null
            };
            nullTrigger.Setters.Add(new Setter(Border.VisibilityProperty, Visibility.Collapsed));
            style.Triggers.Add(nullTrigger);

            var emptyTrigger = new MultiDataTrigger();
            emptyTrigger.Conditions.Add(new Condition(new Binding("PercentWorkshop"), 0));
            emptyTrigger.Conditions.Add(new Condition(new Binding("PercentStock"), 0));
            emptyTrigger.Conditions.Add(new Condition(new Binding("PercentDeficit"), 0));
            emptyTrigger.Setters.Add(new Setter(Border.VisibilityProperty, Visibility.Collapsed));
            style.Triggers.Add(emptyTrigger);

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