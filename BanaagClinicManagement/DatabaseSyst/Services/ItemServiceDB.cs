using BanaagClinicManagement.DatabaseSyst.AppDbContextClasses;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Entity = BanaagClinicManagement.DatabaseSyst.Entity_Classes;

namespace BanaagClinicManagement.DatabaseSyst.Services
{
    public sealed record InventoryItemDto(
            int ItemID,
            string ItemName,
            string CategoryName,
            string SupplierName,
            int Quantity,
            int QuantityThreshold,
            string Status,
            decimal UnitPrice,
            DateTime DateLogged);

    public class ItemServiceDB
    {
        // Hash map keyed by ItemID for O(1) lookup of active items
        private readonly Dictionary<int, Entity.Item> _itemsById = new();

        // Hash map keyed by normalized ItemName -> ItemID for O(1) duplicate checks
        private readonly Dictionary<string, int> _itemIdsByNormalizedName = new(StringComparer.OrdinalIgnoreCase);

        private static string NormalizeName(string name) => name.Trim().ToLowerInvariant();

        private void RebuildCache(IEnumerable<Entity.Item> activeItems)
        {
            _itemsById.Clear();
            _itemIdsByNormalizedName.Clear();

            foreach (var item in activeItems)
            {
                _itemsById[item.ItemID] = item;

                if (!string.IsNullOrWhiteSpace(item.ItemName))
                {
                    _itemIdsByNormalizedName[NormalizeName(item.ItemName)] = item.ItemID;
                }
            }
        }

        private static string ResolveStockStatus(int totalQty, int threshold)
        {
            if (totalQty <= 0)
                return "Out of Stock";

            if (threshold > 0 && totalQty <= threshold)
                return "Low Stock";

            return "In Stock";
        }

        public async Task<List<InventoryItemDto>> GetActiveInventoryRowsAsync()
        {
            await using var db = new AppDbContext();

            var items = await db.Items
                .AsNoTracking()
                .Where(i => i.DateRemove == null)
                .Include(i => i.Category)
                .Include(i => i.Supplier)
                .Include(i => i.Stocks)
                .ToListAsync();

            return items.Select(i =>
            {
                int totalQty = i.Stocks?.Sum(s => s.ItemUnitInStock) ?? 0;
                int threshold = i.QuantityThreshold;
                string status = ResolveStockStatus(totalQty, threshold);

                return new InventoryItemDto(
                    ItemID: i.ItemID,
                    ItemName: i.ItemName ?? string.Empty,
                    CategoryName: i.Category != null && !string.IsNullOrWhiteSpace(i.Category.CategoryName)
                        ? i.Category.CategoryName!
                        : "Uncategorized",
                    SupplierName: i.Supplier != null && !string.IsNullOrWhiteSpace(i.Supplier.SupplierName)
                        ? i.Supplier.SupplierName!
                        : "No Supplier",
                    Quantity: totalQty,
                    QuantityThreshold: threshold,
                    Status: status,
                    UnitPrice: i.ItemUnitPrice,
                    DateLogged: i.DateLogged);
            }).ToList();
        }

        public async Task<Entity.Item> AddItemAsync(
            string itemNameTxBx,      // Item Name
            string itemPriceTxBx,     // Unit Price (e.g., "25.50")
            string itemThresholdTxBx, // Reorder Level (optional int, e.g., "10")
            string itemQuantityTxBx,  // Initial Quantity (e.g., "50")
            int? categoryId = null,
            int? supplierId = null,
            int? inventoryId = null)
        {
            if (string.IsNullOrWhiteSpace(itemNameTxBx))
                throw new ArgumentException("Item name is required.", nameof(itemNameTxBx));

            if (!decimal.TryParse(itemPriceTxBx, out decimal unitPrice) || unitPrice < 0)
                throw new ArgumentException("Enter a valid non-negative unit price.", nameof(itemPriceTxBx));

            int threshold = 0;
            if (!string.IsNullOrWhiteSpace(itemThresholdTxBx) &&
                (!int.TryParse(itemThresholdTxBx, out threshold) || threshold < 0))
                throw new ArgumentException("Enter a valid non-negative reorder level.", nameof(itemThresholdTxBx));

            int initialQuantity = 0;
            if (!string.IsNullOrWhiteSpace(itemQuantityTxBx) &&
                (!int.TryParse(itemQuantityTxBx, out initialQuantity) || initialQuantity < 0))
                throw new ArgumentException("Enter a valid non-negative quantity.", nameof(itemQuantityTxBx));

            string trimmedName = itemNameTxBx.Trim();
            string normalizedKey = NormalizeName(trimmedName);

            await using var db = new AppDbContext();

            // Refresh cache if empty, then check hash map in O(1)
            if (_itemIdsByNormalizedName.Count == 0)
            {
                var existingActive = await db.Items
                    .Where(i => i.DateRemove == null)
                    .ToListAsync();
                RebuildCache(existingActive);
            }

            if (_itemIdsByNormalizedName.ContainsKey(normalizedKey))
                throw new InvalidOperationException($"An active item named \"{trimmedName}\" already exists.");

            var item = new Entity.Item
            {
                ItemName = trimmedName,
                ItemUnitPrice = unitPrice,
                QuantityThreshold = threshold,
                CategoryID = categoryId,
                SupplierID = supplierId,
                InventoryID = inventoryId,
                DateLogged = DateTime.Now
            };

            db.Items.Add(item);
            await db.SaveChangesAsync();

            if (initialQuantity > 0)
            {
                var stock = new Entity.Stock
                {
                    ItemID = item.ItemID,
                    ItemUnitInStock = initialQuantity
                };
                db.Stocks.Add(stock);
                await db.SaveChangesAsync();
            }

            // Update hash maps with the newly saved item
            _itemsById[item.ItemID] = item;
            _itemIdsByNormalizedName[normalizedKey] = item.ItemID;

            return item;
        }

        public async Task RefreshGridAsync(DataGridView dataGridView1)
        {
            await using var db = new AppDbContext();

            var items = await db.Items
                .Where(i => i.DateRemove == null)
                .Include(i => i.Category)
                .Include(i => i.Supplier)
                .Include(i => i.Stocks)
                .ToListAsync();

            // Keep the hash maps synced with active items in the database
            RebuildCache(items);

            var rows = items.Select(i =>
            {
                int totalQty = i.Stocks?.Sum(s => s.ItemUnitInStock) ?? 0;
                int threshold = i.QuantityThreshold;
                string status = ResolveStockStatus(totalQty, threshold);

                return new
                {
                    i.ItemID,
                    ItemName = i.ItemName,
                    Category = i.Category != null ? i.Category.CategoryName : "Uncategorized",
                    Supplier = i.Supplier != null ? i.Supplier.SupplierName : "No Supplier",
                    Quantity = totalQty,
                    Status = status,
                    UnitPrice = i.ItemUnitPrice,
                    DateLogged = i.DateLogged == default || i.DateLogged.Year < 2000
                        ? string.Empty
                        : i.DateLogged.ToString("yyyy-MM-dd HH:mm")
                };
            }).ToList();

            dataGridView1.DataSource = rows;
        }

        public async Task SoftDeleteItemAsync(int itemId)
        {
            await using var db = new AppDbContext();

            if (_itemsById.TryGetValue(itemId, out var cachedItem) && !string.IsNullOrWhiteSpace(cachedItem.ItemName))
            {
                _itemIdsByNormalizedName.Remove(NormalizeName(cachedItem.ItemName));
            }

            var item = await db.Items.FirstOrDefaultAsync(i => i.ItemID == itemId);
            if (item == null)
                throw new InvalidOperationException("Item not found.");

            item.DateRemove = DateTime.UtcNow;
            await db.SaveChangesAsync();

            _itemsById.Remove(itemId);
            if (!string.IsNullOrWhiteSpace(item.ItemName))
            {
                _itemIdsByNormalizedName.Remove(NormalizeName(item.ItemName));
            }
        }
    }
}
