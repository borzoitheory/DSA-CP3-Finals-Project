using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanaagClinicManagement.DatabaseSyst.Entity_Classes
{
    public class MedicationBackground
    {
        [Table("MedicationBackgrounds")]
        public class MedicationBackgrounds
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int MedicationBackgroundID { get; set; }

            public int? StudentEHRID { get; set; }

            [MaxLength(150)]
            public string MedicationStatus { get; set; } = string.Empty;

            [MaxLength(250)]
            public string MedicationAllergy { get; set; } = string.Empty;

            [ForeignKey(nameof(StudentEHRID))]
            public virtual StudentEHR StudentEHR { get; set; }
        }
    }
}
