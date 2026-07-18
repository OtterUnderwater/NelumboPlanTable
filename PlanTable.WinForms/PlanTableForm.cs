using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Integration;

namespace PlanTable.WinForms
{
    public partial class PlanTableForm : Form
    {
        private ElementHost _elementHost;

        public PlanTableForm(Hashtable parameters)
        {
            try
            {
                InitializeComponent();

                _elementHost = new ElementHost
                {
                    Dock = DockStyle.Left,
                    Name = "wpfHost"
                };
                _elementHost.Child = new PlanControl(parameters);
                Controls.Add(_elementHost);
                ConfigureForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при загрузке диаграммы:\n\n{ex.Message}\n\n",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                throw;
            }
        }

        private void ConfigureForm()
        {
            this.Text = "План таблица";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1000, 800);
            this.BackColor = Color.White;
            this.AutoScaleMode = AutoScaleMode.None;
        }
    }
}