using BanaagClinicManagement.Form_Designs;
using BanaagClinicManagement.Main_Classes.Emergency_Plans;
using BanaagClinicManagement.Main_Classes.Student_Electronic_Health_Record;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanaagClinicManagement.DatabaseSyst.Entity_Classes
{
    public class StudentEHR
    {
        [Table("StudentEHRs")]
        public class StudentEHRs
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int StudentEHRID { get; set; }

            [Required]
            [MaxLength(100)]
            public string FirstName { get; set; } = string.Empty;

            [Required]
            [MaxLength(100)]
            public string LastName { get; set; } = string.Empty;

            [MaxLength(150)]
            public string StudentProgram { get; set; } = string.Empty;

            [MaxLength(30)]
            public string PhoneNumber { get; set; } = string.Empty;

            [Column(TypeName = "date")]
            public DateTime DateOfBirth { get; set; }

            [MaxLength(20)]
            public string Gender { get; set; } = string.Empty;

            public double Height { get; set; }

            public double Weight { get; set; }

            [MaxLength(10)]
            public string BloodType { get; set; } = string.Empty;

            [MaxLength(150)]
            public string GuardianName { get; set; } = string.Empty;

            [MaxLength(30)]
            public string GuardianContactNumber { get; set; } = string.Empty;

            [MaxLength(30)]
            public string BloodPressure { get; set; } = string.Empty;

            [MaxLength(255)]
            public string PermanentAddress { get; set; } = string.Empty;

            public virtual ICollection<EmergencyPlan> EmergencyPlans { get; set; } = new List<EmergencyPlan>();
            public virtual ICollection<OutpatientRecord> OutpatientRecords { get; set; } = new List<OutpatientRecord>();
            public virtual ICollection<OperationRecord> OperationRecords { get; set; } = new List<OperationRecord>();
            public virtual ICollection<HospitalizationRecord> HospitalizationRecords { get; set; } = new List<HospitalizationRecord>();
            public virtual ICollection<MedicalHistory> MedicalHistories { get; set; } = new List<MedicalHistory>();
            public virtual ICollection<FamilyHistory> FamilyHistories { get; set; } = new List<FamilyHistory>();
            public virtual ICollection<MedicationBackground> MedicationBackgrounds { get; set; } = new List<MedicationBackground>();

            public double CalculateBMI()
            {
                if (Height <= 0)
                {
                    return 0;
                }

                // Height is assumed in meters if < 3, otherwise converted from centimeters to meters.
                double heightInMeters = Height < 3 ? Height : Height / 100.0;
                return Weight / (heightInMeters * heightInMeters);
            }
        }
    }
}
