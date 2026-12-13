using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanaagClinicManagement.DatabaseSyst.Services.EHRServicesDataBase
{
    public sealed class EhrGridRow
    {
        public string Key { get; init; } = string.Empty;
        public string FullName { get; init; } = string.Empty;
        public int ID { get; init; }
        public string Program { get; init; } = string.Empty;
        public string ContactNumber { get; init; } = string.Empty;
        public DateTime DateLogged { get; init; }
    }
}
