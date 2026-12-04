using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanaagClinicManagement.DatabaseSyst.Entity_Classes
{
    public class FamilyHistory
    {
        [Table("FamilyHistories")]
        public class FamilyHistories
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int FamilyHistoryID { get; set; }

            public int? StudentEHRID { get; set; }

            [Required]
            [MaxLength(100)]
            public string RelativeType { get; set; } = string.Empty;

            [Required]
            [MaxLength(200)]
            public string IllnessName { get; set; } = string.Empty;

            [ForeignKey(nameof(StudentEHRID))]
            public virtual StudentEHR StudentEHR { get; set; }
        }
    }
}
