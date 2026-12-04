using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanaagClinicManagement.DatabaseSyst.Entity_Classes
{
    public class OutpatientRecord
    {
        [Table("OutpatientRecords")]
        public class OutpatientRecords
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int OutpatientRecordID { get; set; }

            public int? StudentEHRID { get; set; }

            public DateTime LogAt { get; set; }

            [MaxLength(500)]
            public string Description { get; set; } = string.Empty;

            [MaxLength(300)]
            public string Diagnosis { get; set; } = string.Empty;

            [MaxLength(300)]
            public string Medication { get; set; } = string.Empty;

            [ForeignKey(nameof(StudentEHRID))]
            public virtual StudentEHR StudentEHR { get; set; }
        }
    }
}
