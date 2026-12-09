using BanaagClinicManagement.DatabaseSyst.AppDbContextClasses;
using BanaagClinicManagement.DatabaseSyst.Services;
using BanaagClinicManagement.Menus.Main;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BanaagClinicManagement.Menus
{
    public partial class InventoryBoard : UserControl
    {
        public InventoryBoard()
        {
            InitializeComponent();
        }
        private void dgvInventory_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            string rowNumber = (e.RowIndex + 1).ToString();

            using (SolidBrush brush = new SolidBrush(Color.Black))
            {
                e.Graphics.DrawString(
                    rowNumber,
                    this.Font,
                    brush,
                    e.RowBounds.Left + 10,
                    e.RowBounds.Top + 4
                );
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AddItemForm addItem = new AddItemForm();
            addItem.Show();
        }
        private readonly ItemServiceDB _itemService = new ItemServiceDB();


        private async void InventoryBoard_Load(object sender, EventArgs e)
        {
            try
            {
                await _itemService.RefreshGridAsync(dataGridView1);
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load items: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            await _itemService.RefreshGridAsync(dataGridView1);
        }
    }
}
