using BanaagClinicManagement.DatabaseSyst.Services;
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

namespace BanaagClinicManagement.Menus.Main
{
    public partial class AddItemForm : Form
    {
        public AddItemForm()
        {
            InitializeComponent();
        }

        private readonly ItemServiceDB _itemService = new ItemServiceDB();

        private async void btnAddItem_Click(object sender, EventArgs e)
        {
            try
            {
                int? categoryId = comboBoxCategory.SelectedValue is int cId ? cId : (int?)null;
                int? supplierId = comboBoxSupplier.SelectedValue is int sId ? sId : (int?)null;

                await _itemService.AddItemAsync(itemNameTxBx.Text, itemPriceTxBx.Text, itemTresholdTxBx.Text, itemQuantityTxBx.Text, categoryId, supplierId);

                itemNameTxBx.Clear();
                itemPriceTxBx.Clear();
                itemTresholdTxBx.Clear();
                itemQuantityTxBx.Clear();
                itemNameTxBx.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
