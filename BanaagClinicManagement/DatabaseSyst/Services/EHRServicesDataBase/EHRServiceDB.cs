using BanaagClinicManagement.DatabaseSyst.AppDbContextClasses;
using BanaagClinicManagement.Main_Classes.Student_Electronic_Health_Record;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Entity = BanaagClinicManagement.DatabaseSyst.Entity_Classes;

namespace BanaagClinicManagement.DatabaseSyst.Services.EHRServicesDataBase
{
    public sealed class EHRServiceDB
    {
        private readonly Func<AppDbContext> _contextFactory;
        private SortedDictionary<EhrLogKey, Entity.StudentEHR> _recordsByDate;
        private bool _descending;

        public EHRServiceDB(Func<AppDbContext> contextFactory, bool descending = true)
        {
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
            _descending = descending;
            _recordsByDate = CreateSortedDictionary(descending);
        }

        private static SortedDictionary<EhrLogKey, Entity.StudentEHR> CreateSortedDictionary(bool descending)
        {
            if (!descending)
            {
                return new SortedDictionary<EhrLogKey, Entity.StudentEHR>();
            }

            var reverseComparer = Comparer<EhrLogKey>.Create((a, b) => b.CompareTo(a));
            return new SortedDictionary<EhrLogKey, Entity.StudentEHR>(reverseComparer);
        }

        public async Task RefreshFromDatabaseAsync(bool? descending = null)
        {
            if (descending.HasValue)
            {
                _descending = descending.Value;
            }

            await using var db = _contextFactory();
            List<Entity.StudentEHR> records = await db.StudentEHRs
                .AsNoTracking()
                .Include(e => e.MedicalHistories)
                .Include(e => e.FamilyHistories)
                .Include(e => e.HospitalizationRecords)
                .Include(e => e.OperationRecords)
                .Include(e => e.MedicationBackgrounds)
                .ToListAsync();

            var freshDict = CreateSortedDictionary(_descending);
            foreach (var record in records)
            {
                var key = new EhrLogKey(record.DateLogged, record.StudentEHRID);
                freshDict[key] = record;
            }

            _recordsByDate = freshDict;
        }

        public async Task<Entity.StudentEHR?> GetRecordWithDetailsAsync(int studentEhrId)
        {
            await using var db = _contextFactory();
            return await db.StudentEHRs
                .Include(e => e.MedicalHistories)
                .Include(e => e.FamilyHistories)
                .Include(e => e.HospitalizationRecords)
                .Include(e => e.OperationRecords)
                .Include(e => e.MedicationBackgrounds)
                .FirstOrDefaultAsync(e => e.StudentEHRID == studentEhrId);
        }

        public async Task<Entity.StudentEHR> SubmitFormAsync(Entity.StudentEHR record)
        {
            record.DateLogged = record.DateLogged == default ? DateTime.Now : record.DateLogged;
            record.DateRemoved = null;

            await using var db = _contextFactory();
            db.StudentEHRs.Add(record);
            await db.SaveChangesAsync();

            var key = new EhrLogKey(record.DateLogged, record.StudentEHRID);
            _recordsByDate[key] = record;
            return record;
        }

        public Entity.StudentEHR? GetRecordById(int studentEhrId)
        {
            return _recordsByDate.Values.FirstOrDefault(r => r.StudentEHRID == studentEhrId);
        }

        public List<string> GetDistinctPrograms()
        {
            return _recordsByDate.Values
                .Where(r => r.DateRemoved == null && !string.IsNullOrWhiteSpace(r.StudentProgram))
                .Select(r => r.StudentProgram.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(p => p)
                .ToList();
        }

        public async Task<bool> UpdateRecordAsync(Entity.StudentEHR updated)
        {
            await using var db = _contextFactory();
            Entity.StudentEHR? existing = await db.StudentEHRs
                .Include(e => e.MedicalHistories)
                .Include(e => e.FamilyHistories)
                .Include(e => e.HospitalizationRecords)
                .Include(e => e.OperationRecords)
                .Include(e => e.MedicationBackgrounds)
                .FirstOrDefaultAsync(e => e.StudentEHRID == updated.StudentEHRID);

            if (existing is null)
            {
                return false;
            }

            existing.FirstName = updated.FirstName;
            existing.MiddleName = updated.MiddleName;
            existing.LastName = updated.LastName;
            existing.StudentProgram = updated.StudentProgram;
            existing.PhoneNumber = updated.PhoneNumber;
            existing.DateOfBirth = updated.DateOfBirth;
            existing.Gender = updated.Gender;
            existing.Height = updated.Height;
            existing.Weight = updated.Weight;
            existing.BloodType = updated.BloodType;
            existing.GuardianName = updated.GuardianName;
            existing.GuardianContactNumber = updated.GuardianContactNumber;
            existing.BloodPressure = updated.BloodPressure;
            existing.PermanentAddress = updated.PermanentAddress;
            existing.DateRemoved = updated.DateRemoved;

            existing.SmokesCigarettes = updated.SmokesCigarettes;
            existing.SticksPerDay = updated.SticksPerDay;
            existing.YearsSmoked = updated.YearsSmoked;
            existing.DrinksAlcohol = updated.DrinksAlcohol;
            existing.AlcoholFrequency = updated.AlcoholFrequency;
            existing.CurrentMedications = updated.CurrentMedications;
            existing.Allergies = updated.Allergies;

            existing.MenstrualStartAge = updated.MenstrualStartAge;
            existing.PeriodsRegular = updated.PeriodsRegular;
            existing.IrregularFrequency = updated.IrregularFrequency;
            existing.PeriodDurationDays = updated.PeriodDurationDays;
            existing.PregnanciesCount = updated.PregnanciesCount;
            existing.LiveChildrenCount = updated.LiveChildrenCount;
            existing.LastDoctorExamDate = updated.LastDoctorExamDate;
            existing.PhysicianName = updated.PhysicianName;
            existing.PrimaryPhysicianName = updated.PrimaryPhysicianName;
            existing.PrimaryPhysicianContact = updated.PrimaryPhysicianContact;

            SyncMedicalHistories(db, existing, updated.MedicalHistories);
            SyncFamilyHistories(db, existing, updated.FamilyHistories);
            SyncHospitalizations(db, existing, updated.HospitalizationRecords);
            SyncOperations(db, existing, updated.OperationRecords);
            SyncMedicationBackgrounds(db, existing, updated.MedicationBackgrounds);

            await db.SaveChangesAsync();

            var oldKeys = _recordsByDate.Keys
                .Where(k => k.StudentEHRID == updated.StudentEHRID)
                .ToList();
            foreach (var k in oldKeys)
            {
                _recordsByDate.Remove(k);
            }

            Entity.StudentEHR? refreshed = await db.StudentEHRs
                .AsNoTracking()
                .Include(e => e.MedicalHistories)
                .Include(e => e.FamilyHistories)
                .Include(e => e.HospitalizationRecords)
                .Include(e => e.OperationRecords)
                .Include(e => e.MedicationBackgrounds)
                .FirstOrDefaultAsync(e => e.StudentEHRID == updated.StudentEHRID) ?? existing;

            var newKey = new EhrLogKey(refreshed.DateLogged, refreshed.StudentEHRID);
            _recordsByDate[newKey] = refreshed;
            return true;
        }

        private static void SyncMedicalHistories(
            AppDbContext db,
            Entity.StudentEHR existing,
            ICollection<Entity.MedicalHistory>? incoming)
        {
            List<Entity.MedicalHistory> desired = (incoming ?? Array.Empty<Entity.MedicalHistory>())
                .Where(m => !string.IsNullOrWhiteSpace(m.IllnessName))
                .GroupBy(m => m.IllnessName.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(g => g.First())
                .ToList();

            foreach (Entity.MedicalHistory current in existing.MedicalHistories.ToList())
            {
                bool stillSelected = desired.Any(d =>
                    string.Equals(d.IllnessName?.Trim(), current.IllnessName?.Trim(), StringComparison.OrdinalIgnoreCase));

                if (!stillSelected)
                {
                    existing.MedicalHistories.Remove(current);
                    db.Entry(current).State = EntityState.Deleted;
                }
            }

            foreach (Entity.MedicalHistory item in desired)
            {
                string illness = item.IllnessName.Trim();
                bool alreadyExists = existing.MedicalHistories.Any(m =>
                    string.Equals(m.IllnessName?.Trim(), illness, StringComparison.OrdinalIgnoreCase));

                if (!alreadyExists)
                {
                    existing.MedicalHistories.Add(new Entity.MedicalHistory
                    {
                        IllnessName = illness,
                        DiagnosedAt = item.DiagnosedAt == default ? DateTime.Today : item.DiagnosedAt
                    });
                }
            }
        }

        private static void SyncFamilyHistories(
            AppDbContext db,
            Entity.StudentEHR existing,
            ICollection<Entity.FamilyHistory>? incoming)
        {
            List<Entity.FamilyHistory> desired = (incoming ?? Array.Empty<Entity.FamilyHistory>())
                .Where(f => !string.IsNullOrWhiteSpace(f.IllnessName))
                .GroupBy(f => f.IllnessName.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(g => g.First())
                .ToList();

            foreach (Entity.FamilyHistory current in existing.FamilyHistories.ToList())
            {
                bool stillSelected = desired.Any(d =>
                    string.Equals(d.IllnessName?.Trim(), current.IllnessName?.Trim(), StringComparison.OrdinalIgnoreCase));

                if (!stillSelected)
                {
                    existing.FamilyHistories.Remove(current);
                    db.Entry(current).State = EntityState.Deleted;
                }
            }

            foreach (Entity.FamilyHistory item in desired)
            {
                string condition = item.IllnessName.Trim();
                bool alreadyExists = existing.FamilyHistories.Any(f =>
                    string.Equals(f.IllnessName?.Trim(), condition, StringComparison.OrdinalIgnoreCase));

                if (!alreadyExists)
                {
                    existing.FamilyHistories.Add(new Entity.FamilyHistory
                    {
                        RelativeType = string.IsNullOrWhiteSpace(item.RelativeType) ? "Relative" : item.RelativeType.Trim(),
                        IllnessName = condition
                    });
                }
            }
        }

        private static void SyncHospitalizations(
            AppDbContext db,
            Entity.StudentEHR existing,
            ICollection<Entity.HospitalizationRecord>? incoming)
        {
            foreach (Entity.HospitalizationRecord current in existing.HospitalizationRecords.ToList())
            {
                existing.HospitalizationRecords.Remove(current);
                db.Entry(current).State = EntityState.Deleted;
            }

            foreach (Entity.HospitalizationRecord item in incoming ?? Array.Empty<Entity.HospitalizationRecord>())
            {
                existing.HospitalizationRecords.Add(new Entity.HospitalizationRecord
                {
                    ReasonOfHospitalization = item.ReasonOfHospitalization,
                    Hospital = item.Hospital,
                    Year = item.Year
                });
            }
        }

        private static void SyncOperations(
            AppDbContext db,
            Entity.StudentEHR existing,
            ICollection<Entity.OperationRecord>? incoming)
        {
            foreach (Entity.OperationRecord current in existing.OperationRecords.ToList())
            {
                existing.OperationRecords.Remove(current);
                db.Entry(current).State = EntityState.Deleted;
            }

            foreach (Entity.OperationRecord item in incoming ?? Array.Empty<Entity.OperationRecord>())
            {
                existing.OperationRecords.Add(new Entity.OperationRecord
                {
                    OperationPerformed = item.OperationPerformed,
                    Hospital = item.Hospital,
                    Year = item.Year
                });
            }
        }

        private static void SyncMedicationBackgrounds(
            AppDbContext db,
            Entity.StudentEHR existing,
            ICollection<Entity.MedicationBackground>? incoming)
        {
            foreach (Entity.MedicationBackground current in existing.MedicationBackgrounds.ToList())
            {
                existing.MedicationBackgrounds.Remove(current);
                db.Entry(current).State = EntityState.Deleted;
            }

            foreach (Entity.MedicationBackground item in incoming ?? Array.Empty<Entity.MedicationBackground>())
            {
                existing.MedicationBackgrounds.Add(new Entity.MedicationBackground
                {
                    MedicationStatus = item.MedicationStatus,
                    MedicationAllergy = item.MedicationAllergy
                });
            }
        }

        public async Task<bool> SoftDeleteRecordAsync(int studentEhrId)
        {
            await using var db = _contextFactory();
            Entity.StudentEHR? existing = await db.StudentEHRs.FindAsync(studentEhrId);
            if (existing is null)
            {
                return false;
            }

            DateTime removedAt = DateTime.Now;
            existing.DateRemoved = removedAt;
            await db.SaveChangesAsync();

            if (_recordsByDate.Values.FirstOrDefault(r => r.StudentEHRID == studentEhrId) is Entity.StudentEHR cached)
            {
                cached.DateRemoved = removedAt;
            }

            return true;
        }

        public List<EhrGridRow> QueryGridRows(
            bool descending,
            string? programFilter = null,
            string? recentsFilter = null,
            string? similarValue = null,
            string? similarField = null)
        {
            _descending = descending;
            _recordsByDate = RebuildWithOrder(_recordsByDate, _descending);

            DateTime now = DateTime.Now;
            DateTime? cutoff = recentsFilter switch
            {
                "Today" => now.Date,
                "Last 7 Days" => now.AddDays(-7),
                "Last 30 Days" => now.AddDays(-30),
                _ => null
            };

            string trimmedProgram = (programFilter ?? string.Empty).Trim();
            string trimmedSimilar = (similarValue ?? string.Empty).Trim();

            return _recordsByDate
                .Where(kvp => kvp.Value.DateRemoved == null)
                .Where(kvp => string.IsNullOrWhiteSpace(trimmedProgram) ||
                              string.Equals(trimmedProgram, "All", StringComparison.OrdinalIgnoreCase) ||
                              string.Equals(kvp.Value.StudentProgram?.Trim(), trimmedProgram, StringComparison.OrdinalIgnoreCase))
                .Where(kvp => cutoff is null || kvp.Value.DateLogged >= cutoff.Value)
                .Where(kvp => string.IsNullOrWhiteSpace(trimmedSimilar) ||
                              MatchesField(kvp.Value, similarField ?? nameof(Entity.StudentEHR.StudentProgram), trimmedSimilar))
                .Select(kvp => ToGridRow(kvp.Key, kvp.Value))
                .ToList();
        }

        private static SortedDictionary<EhrLogKey, Entity.StudentEHR> RebuildWithOrder(
            SortedDictionary<EhrLogKey, Entity.StudentEHR> source,
            bool descending)
        {
            var target = CreateSortedDictionary(descending);
            foreach (var pair in source)
            {
                target[pair.Key] = pair.Value;
            }
            return target;
        }

        private static bool MatchesField(Entity.StudentEHR item, string fieldName, string target)
        {
            string value = fieldName switch
            {
                nameof(Entity.StudentEHR.StudentProgram) => item.StudentProgram,
                nameof(Entity.StudentEHR.BloodType) => item.BloodType,
                nameof(Entity.StudentEHR.LastName) => item.LastName,
                nameof(Entity.StudentEHR.FirstName) => item.FirstName,
                nameof(Entity.StudentEHR.PhoneNumber) => item.PhoneNumber,
                _ => item.GetFullName()
            };

            return !string.IsNullOrWhiteSpace(value) &&
                   value.Contains(target, StringComparison.OrdinalIgnoreCase);
        }

        private static EhrGridRow ToGridRow(EhrLogKey key, Entity.StudentEHR item) => new()
        {
            Key = $"{key.DateLogged:yyyy-MM-dd HH:mm:ss}#{key.StudentEHRID}",
            FullName = item.GetFullName(),
            ID = item.StudentEHRID,
            Program = item.StudentProgram,
            ContactNumber = item.PhoneNumber,
            DateLogged = key.DateLogged
        };
    }
}