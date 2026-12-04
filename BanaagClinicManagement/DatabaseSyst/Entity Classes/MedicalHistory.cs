using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanaagClinicManagement.DatabaseSyst.Entity_Classes
{
    public class MedicalHistory
    {
        [Table("MedicalHistories")]
        public class MedicalHistories
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int MedicalHistoryID { get; set; }

            public int? StudentEHRID { get; set; }

            [Required]
            [MaxLength(200)]
            public string IllnessName { get; set; } = string.Empty;

            [Column(TypeName = "date")]
            public DateTime DiagnosedAt { get; set; }

            [ForeignKey(nameof(StudentEHRID))]
            public virtual StudentEHR StudentEHR { get; set; }
        }
    }
}
