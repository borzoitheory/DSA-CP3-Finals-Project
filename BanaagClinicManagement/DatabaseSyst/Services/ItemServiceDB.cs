using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BanaagClinicManagement.DatabaseSyst.AppDbContextClasses;
using Entity = BanaagClinicManagement.DatabaseSyst.Entity_Classes;

namespace BanaagClinicManagement.DatabaseSyst.Services
{
    public class ItemServiceDB
    {
        public async Task<Entity.Item> AddItemAsync(
            string textBox1, // Item Name
            string textBox2, // Unit Price (e.g., "25.50")
            string textBox3, // Reorder Level (optional int, e.g., "10")
            int? categoryId = null,
            int? supplierId = null,
            int? inventoryId = null)
        {
            if (string.IsNullOrWhiteSpace(textBox1))
                throw new ArgumentException("Item name is required.", nameof(textBox1));

            if (!decimal.TryParse(textBox2, out decimal unitPrice) || unitPrice < 0)
                throw new ArgumentException("Enter a valid non-negative unit price.", nameof(textBox2));

            int reorderLevel = 0;
            if (!string.IsNullOrWhiteSpace(textBox3) && (!int.TryParse(textBox3, out reorderLevel) || reorderLevel < 0))
                throw new ArgumentException("Enter a valid non-negative reorder level.", nameof(textBox3));

            await using var db = new AppDbContext();
            await db.Database.MigrateAsync();

            var item = new Entity.Item
            {
                ItemName = textBox1.Trim(),
                ItemUnitPrice = unitPrice,
                QuantityThreshold = reorderLevel,
                CategoryID = categoryId,
                SupplierID = supplierId,
                InventoryID = inventoryId
            };

            db.Items.Add(item);
            await db.SaveChangesAsync();
            return item;
        }

        public async Task RefreshGridAsync(DataGridView dataGridView1)
        {
            await using var db = new AppDbContext();

            var rows = await db.Items
                .Include(i => i.Category)
                .Include(i => i.Supplier)
                .Select(i => new
                {
                    i.ItemID,
                    ItemName = i.ItemName,
                    Category = i.Category != null ? i.Category.CategoryName : string.Empty,
                    Supplier = i.Supplier != null ? i.Supplier.SupplierName : string.Empty,
                    UnitPrice = i.ItemUnitPrice
                })
                .ToListAsync();

            db.Items.Add(item);
            await db.SaveChangesAsync();
            dataGridView1.DataSource = rows;
        }
    }
}
