using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BanaagClinicManagement.DatabaseSyst.Entity_Classes
{
    public class Account
    {
        [Table("Accounts")]
        public class Accounts
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int NurseID { get; set; }

            [Required]
            [MaxLength(100)]
            public string UserName { get; set; } = string.Empty;

            [Required]
            [MaxLength(255)]
            public string UserPassword { get; set; } = string.Empty;

            [Required]
            [MaxLength(100)]
            public string UserFirstName { get; set; } = string.Empty;

            [Required]
            [MaxLength(100)]
            public string UserLastName { get; set; } = string.Empty;

            [MaxLength(255)]
            public string UserAddress { get; set; } = string.Empty;

            [MaxLength(30)]
            public string UserContactNumber { get; set; } = string.Empty;

            public DateTime LogAt { get; set; }

            public DateTime CreatedAt { get; set; }

            public DateTime UpdatedAt { get; set; }

            public DateTime DeletedAt { get; set; }
        }
    }
}
