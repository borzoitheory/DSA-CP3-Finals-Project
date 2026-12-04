using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanaagClinicManagement.DatabaseSyst.Entity_Classes
{
    public class Stock
    {
        [Table("Stocks")]
        public class Stocks
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int StockID { get; set; }

            public int? ItemID { get; set; }

            public int ItemUnitInStock { get; set; }

            [Column(TypeName = "date")]
            public DateTime DateProcured { get; set; }

            public DateTime CreatedAt { get; set; }

            public DateTime UpdatedAt { get; set; }

            [ForeignKey(nameof(ItemID))]
            public virtual Item Item { get; set; }
        }
    }
}
