using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanaagClinicManagement.DatabaseSyst.Services.EHRServicesDataBase
{
    public sealed record EhrLogKey(DateTime DateLogged, int StudentEHRID) : IComparable<EhrLogKey>
    {
        public int CompareTo(EhrLogKey? other)
        {
            if (other is null) return 1;

            int dateComparison = DateLogged.CompareTo(other.DateLogged);
            return dateComparison != 0
                ? dateComparison
                : StudentEHRID.CompareTo(other.StudentEHRID);
        }
    }
}
