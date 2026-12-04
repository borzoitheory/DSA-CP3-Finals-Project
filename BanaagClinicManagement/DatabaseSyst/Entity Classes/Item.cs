using BanaagClinicManagement.Main_Classes.Inventories.Items;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanaagClinicManagement.DatabaseSyst.Entity_Classes
{
    public class Item
    {
        [Table("Items")]
        public class Items
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int ItemID { get; set; }

            public int? InventoryID { get; set; }

            public int? CategoryID { get; set; }

            public int? SupplierID { get; set; }

            [Required]
            [MaxLength(150)]
            public string ItemName { get; set; } = string.Empty;

            [MaxLength(500)]
            public string ItemDescription { get; set; } = string.Empty;

            public int ItemQuantity { get; set; }

            public int QuantityThreshold { get; set; }

            [Column(TypeName = "decimal(18,2)")]
            public decimal ItemUnitPrice { get; set; }

            [ForeignKey(nameof(InventoryID))]
            public virtual Inventory Inventory { get; set; }

            [ForeignKey(nameof(CategoryID))]
            public virtual Category Category { get; set; }

            [ForeignKey(nameof(SupplierID))]
            public virtual Supplier Supplier { get; set; }

            public virtual ICollection<Stock> Stocks { get; set; } = new List<Stock>();
            public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
        }
    }
}
