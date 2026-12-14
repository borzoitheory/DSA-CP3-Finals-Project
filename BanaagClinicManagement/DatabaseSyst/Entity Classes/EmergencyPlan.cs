using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanaagClinicManagement.DatabaseSyst.Entity_Classes
{
    [Table("EmergencyPlans")]
    public class EmergencyPlan
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PlanID { get; set; }

        public int? StudentEHRID { get; set; }

        [MaxLength(150)]
        public string EmergencyContact { get; set; } = string.Empty;

        [MaxLength(50)]
        public string PhoneNumber { get; set; } = string.Empty;

        [MaxLength(500)]
        public string EmergencyDescription { get; set; } = string.Empty;

        [MaxLength(500)]
        public string InitialAssessment { get; set; } = string.Empty;

        [MaxLength(500)]
        public string CaseList { get; set; } = string.Empty;

        public DateTime DateLogged { get; set; } = DateTime.Now;

        public DateTime? DateRemove { get; set; }

        [ForeignKey(nameof(StudentEHRID))]
        public virtual StudentEHR? StudentEHR { get; set; }
    }
}
