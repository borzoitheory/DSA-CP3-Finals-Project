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

        private void addItemBtn_Click(object sender, EventArgs e)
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

        private async void dgvRefreshBtn_Click(object sender, EventArgs e)
        {
            await _itemService.RefreshGridAsync(dataGridView1);
        }

        private async void removeItemBtn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select an item row first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // kapareho ng "ItemID" galing sa RefreshGridAsync 
            object? idValue = dataGridView1.CurrentRow.Cells["ItemID"]?.Value;
            if (idValue == null || !int.TryParse(idValue.ToString(), out int itemId))
            {
                MessageBox.Show("Could not read the selected item's ID.", "Selection Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string itemName = dataGridView1.CurrentRow.Cells["ItemName"]?.Value?.ToString() ?? "this item";

            DialogResult confirm = MessageBox.Show(
                $"Delete \"{itemName}\"?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                await _itemService.SoftDeleteItemAsync(itemId);
                await _itemService.RefreshGridAsync(dataGridView1);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete item: {ex.Message}", "Delete Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
