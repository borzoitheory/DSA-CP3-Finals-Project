using BanaagClinicManagement.DatabaseSyst.AppDbContextClasses;
using BanaagClinicManagement.DatabaseSyst.Services.EHRServicesDataBase;
using BanaagClinicManagement.Form_Designs;
using BanaagClinicManagement.Main_Classes.Calendar_and_Events;
using BanaagClinicManagement.Main_Classes.Emergency_Plans;
using BanaagClinicManagement.Main_Classes.Student_Electronic_Health_Record;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BanaagClinicManagement.DatabaseSyst.Entity_Classes
{
    public class StudentEHR
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int StudentEHRID { get; set; }

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string MiddleName { get; set; } = string.Empty;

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

        public DateTime DateLogged { get; set; } = DateTime.Now;

        // Soft-delete timestamp: non-null means removed and hidden from EHRBoard grid
        public DateTime? DateRemoved { get; set; }

        public bool SmokesCigarettes { get; set; }
        public int? SticksPerDay { get; set; }
        public int? YearsSmoked { get; set; }
        public bool DrinksAlcohol { get; set; }

        [MaxLength(100)]
        public string AlcoholFrequency { get; set; } = string.Empty;

        [MaxLength(255)]
        public string CurrentMedications { get; set; } = string.Empty;

        [MaxLength(255)]
        public string Allergies { get; set; } = string.Empty;

        public int? MenstrualStartAge { get; set; }
        public bool? PeriodsRegular { get; set; }

        [MaxLength(100)]
        public string IrregularFrequency { get; set; } = string.Empty;

        public int? PeriodDurationDays { get; set; }
        public int? PregnanciesCount { get; set; }
        public int? LiveChildrenCount { get; set; }

        [Column(TypeName = "date")]
        public DateTime? LastDoctorExamDate { get; set; }

        [MaxLength(150)]
        public string PhysicianName { get; set; } = string.Empty;

        [MaxLength(150)]
        public string PrimaryPhysicianName { get; set; } = string.Empty;

        [MaxLength(30)]
        public string PrimaryPhysicianContact { get; set; } = string.Empty;

        public virtual ICollection<EmergencyPlan> EmergencyPlans { get; set; } = new List<EmergencyPlan>();
        public virtual ICollection<OutpatientRecord> OutpatientRecords { get; set; } = new List<OutpatientRecord>();
        public virtual ICollection<OperationRecord> OperationRecords { get; set; } = new List<OperationRecord>();
        public virtual ICollection<HospitalizationRecord> HospitalizationRecords { get; set; } = new List<HospitalizationRecord>();
        public virtual ICollection<MedicalHistory> MedicalHistories { get; set; } = new List<MedicalHistory>();
        public virtual ICollection<FamilyHistory> FamilyHistories { get; set; } = new List<FamilyHistory>();
        public virtual ICollection<MedicationBackground> MedicationBackgrounds { get; set; } = new List<MedicationBackground>();

        public string GetFullName()
        {
            var parts = new[] { FirstName, MiddleName, LastName }
                .Where(s => !string.IsNullOrWhiteSpace(s));
            return string.Join(" ", parts);
        }
    }
}
