using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanaagClinicManagement.DatabaseSyst.Services.OPRServicesDataBase
{
    public sealed class OutpatientGridRow
    {
        public int ID { get; init; }
        public string PatientName { get; init; } = string.Empty;
        public string IdNumber { get; init; } = string.Empty;
        public string StudentNumber { get; init; } = string.Empty;
        public string Program { get; init; } = string.Empty;
        public DateTime RecordDate { get; init; }
        public DateTime DateLogged { get; set; }
        public string Diagnosis { get; init; } = string.Empty;
        public string Medication { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
    }
}
