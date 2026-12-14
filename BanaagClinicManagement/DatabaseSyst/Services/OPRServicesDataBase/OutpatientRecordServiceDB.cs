using BanaagClinicManagement.DatabaseSyst.AppDbContextClasses;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity = BanaagClinicManagement.DatabaseSyst.Entity_Classes;

namespace BanaagClinicManagement.DatabaseSyst.Services.OPRServicesDataBase
{
    public class OutpatientRecordServiceDB
    {
        public async Task<Entity.OutpatientRecord> AddRecordAsync(Entity.OutpatientRecord record)
        {
            if (record == null)
                throw new ArgumentNullException(nameof(record));

            await using var db = new AppDbContext();
            db.OutpatientRecords.Add(record); // match DbSet name in AppDbContext
            await db.SaveChangesAsync();
            return record;
        }

        public async Task UpdateRecordAsync(Entity.OutpatientRecord updated)
        {
            await using var db = new AppDbContext();
            Entity.OutpatientRecord? existing = await db.OutpatientRecords
                .FirstOrDefaultAsync(r => r.OutpatientRecordID == updated.OutpatientRecordID);

            if (existing is null)
                throw new InvalidOperationException("Outpatient record was not found.");

            existing.StudentEHRID = updated.StudentEHRID;
            existing.StudentNumber = updated.StudentNumber;
            existing.LogAt = updated.LogAt;
            existing.Description = updated.Description;
            existing.Diagnosis = updated.Diagnosis;
            existing.Medication = updated.Medication;
            existing.DateRemove = updated.DateRemove;

            await db.SaveChangesAsync();
        }

        public async Task<List<Entity.OutpatientRecord>> GetActiveRecordsWithEhrAsync()
        {
            await using var db = new AppDbContext();
            return await db.OutpatientRecords
                .AsNoTracking()
                .Include(r => r.StudentEHR)
                .Where(r => r.DateRemove == null)
                .OrderByDescending(r => r.LogAt)
                .ToListAsync();
        }

        public async Task<int?> FindMatchingStudentEhrIdAsync(string? idNumberOrStudentId, string? patientName)
        {
            await using var db = new AppDbContext();

            string cleanedId = (idNumberOrStudentId ?? string.Empty).Trim();
            string cleanedName = NormalizeName(patientName);

            var activeEhrs = await db.StudentEHRs
                .AsNoTracking()
                .Where(e => e.DateRemoved == null)
                .ToListAsync();

            // 1. Optional numeric match by StudentEHRID if a numeric ID string was supplied
            if (!string.IsNullOrWhiteSpace(cleanedId) && int.TryParse(cleanedId, out int parsedEhrId))
            {
                var byEhrId = activeEhrs.FirstOrDefault(e => e.StudentEHRID == parsedEhrId);
                if (byEhrId != null)
                    return byEhrId.StudentEHRID;
            }

            // 2. Match by full name against active StudentEHR records
            if (!string.IsNullOrWhiteSpace(cleanedName))
            {
                foreach (var ehr in activeEhrs)
                {
                    string firstMiddleLast = NormalizeName($"{ehr.FirstName} {ehr.MiddleName} {ehr.LastName}");
                    string firstLast = NormalizeName($"{ehr.FirstName} {ehr.LastName}");
                    string lastFirstMiddle = NormalizeName($"{ehr.LastName}, {ehr.FirstName} {ehr.MiddleName}");
                    string lastFirst = NormalizeName($"{ehr.LastName}, {ehr.FirstName}");

                    if (cleanedName == firstMiddleLast
                        || cleanedName == firstLast
                        || cleanedName == lastFirstMiddle
                        || cleanedName == lastFirst)
                    {
                        return ehr.StudentEHRID;
                    }
                }
            }

            return null;
        }

        private static string NormalizeName(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            return string.Join(" ", value.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries))
                .ToLowerInvariant();
        }
    }
}
