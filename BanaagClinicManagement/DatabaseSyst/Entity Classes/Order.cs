using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanaagClinicManagement.DatabaseSyst.Entity_Classes
{
    public class Order
    {
        [Table("Orders")]
        public class Orders
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int OrderID { get; set; }

            public int? ItemID { get; set; }

            public int? SupplierID { get; set; }

            public int ItemQuantity { get; set; }

            public DateTime OrderAt { get; set; }

            [ForeignKey(nameof(ItemID))]
            public virtual Item Item { get; set; }

            [ForeignKey(nameof(SupplierID))]
            public virtual Supplier Supplier { get; set; }
        }
    }
}
