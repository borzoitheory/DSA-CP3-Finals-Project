using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanaagClinicManagement.DatabaseSyst.Entity_Classes
{
    public class HospitalizationRecord
    {
        [Table("HospitalizationRecords")]
        public class HospitalizationRecords
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int HospitalizationID { get; set; }

            public int? StudentEHRID { get; set; }

            [Required]
            [MaxLength(300)]
            public string ReasonOfHospitalization { get; set; } = string.Empty;

            public int Year { get; set; }

            [MaxLength(200)]
            public string Hospital { get; set; } = string.Empty;

            [ForeignKey(nameof(StudentEHRID))]
            public virtual StudentEHR StudentEHR { get; set; }
        }
    }
}
