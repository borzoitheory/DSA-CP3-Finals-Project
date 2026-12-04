using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanaagClinicManagement.DatabaseSyst.Entity_Classes
{
    public class Inventory
    {
        [Table("Inventories")]
        public class Inventories
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int InventoryID { get; set; }

            [MaxLength(100)]
            public string QuantityStatus { get; set; } = string.Empty;

            public DateTime LogAt { get; set; }

            public DateTime AccessedAt { get; set; }

            public virtual ICollection<Item> Items { get; set; } = new List<Item>();
        }
    }
}
