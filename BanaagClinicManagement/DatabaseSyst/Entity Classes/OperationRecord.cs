using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanaagClinicManagement.DatabaseSyst.Entity_Classes
{
    public class OperationRecord
    {
        [Table("OperationRecords")]
        public class OperationRecords
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int OperationID { get; set; }

            public int? StudentEHRID { get; set; }

            [Required]
            [MaxLength(250)]
            public string OperationPerformed { get; set; } = string.Empty;

            public int Year { get; set; }

            [MaxLength(200)]
            public string Hospital { get; set; } = string.Empty;

            [ForeignKey(nameof(StudentEHRID))]
            public virtual StudentEHR StudentEHR { get; set; }
        }
    }
}
