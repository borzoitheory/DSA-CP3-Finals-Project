using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanaagClinicManagement.DatabaseSyst.Entity_Classes
{
    public class Category
    {
        [Table("Categories")]
        public class Categories
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int CategoryID { get; set; }

            [Required]
            [MaxLength(150)]
            public string CategoryName { get; set; } = string.Empty;

            [MaxLength(500)]
            public string CategoryDescription { get; set; } = string.Empty;

            public virtual ICollection<Item> Items { get; set; } = new List<Item>();
        }
    }
}
