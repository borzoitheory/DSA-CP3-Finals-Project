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
    public class Supplier
    {
        [Table("Suppliers")]
        public class Suppliers
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int SupplierID { get; set; }

            [Required]
            [MaxLength(150)]
            public string SupplierName { get; set; } = string.Empty;

            [MaxLength(100)]
            public string SupplierContact { get; set; } = string.Empty;

            [MaxLength(500)]
            public string SupplierDescription { get; set; } = string.Empty;

            [MaxLength(255)]
            public string Address { get; set; } = string.Empty;

            [MaxLength(150)]
            public string EmailAddress { get; set; } = string.Empty;

            public virtual ICollection<Item> Items { get; set; } = new List<Item>();
            public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
        }
    }
}
