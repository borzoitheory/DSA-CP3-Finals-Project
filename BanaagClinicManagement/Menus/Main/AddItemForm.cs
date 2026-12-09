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
                await _itemService.AddItemAsync(textBox1.Text, textBox2.Text, textBox3.Text);

                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox1.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
