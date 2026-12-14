using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BanaagClinicManagement.DatabaseSyst.AppDbContextClasses;
using Microsoft.EntityFrameworkCore;
using EventEntity = BanaagClinicManagement.DatabaseSyst.Entity_Classes.Event;

namespace BanaagClinicManagement.Event
{
    public static class CalendarEventStore
    {
        public static event Action? EventsChanged;

        // Optional: maps a NurseID to a CalendarID if you assign calendars per nurse in app memory
        private static readonly ConcurrentDictionary<int, int> NurseCalendarMap = new();

        public static void SetCalendarForNurse(int nurseId, int calendarId)
        {
            if (nurseId > 0 && calendarId > 0)
                NurseCalendarMap[nurseId] = calendarId;
        }

        private static int? ResolveCalendarId(int nurseId, int? explicitCalendarId)
        {
            if (explicitCalendarId.HasValue)
                return explicitCalendarId.Value;

            if (nurseId > 0 && NurseCalendarMap.TryGetValue(nurseId, out int mappedCalendarId))
                return mappedCalendarId;

            return null;
        }

        public static async Task<EventEntity> AddEventAsync(int nurseId, EventEntity draft)
        {
            await using var db = new AppDbContext();

            draft.CalendarID = ResolveCalendarId(nurseId, draft.CalendarID);
            draft.CreatedAt = DateTime.Now;
            draft.UpdatedAt = DateTime.Now;

            db.Events.Add(draft);
            await db.SaveChangesAsync();

            EventsChanged?.Invoke();
            return draft;
        }

        public static async Task<List<EventEntity>> GetEventsForDateAsync(int nurseId, DateTime date)
        {
            await using var db = new AppDbContext();
            DateTime startOfDay = date.Date;
            DateTime endOfDay = startOfDay.AddDays(1);
            int? calendarId = ResolveCalendarId(nurseId, null);

            IQueryable<EventEntity> query = db.Events
                .AsNoTracking()
                .Where(e =>
                    e.StartAt >= startOfDay &&
                    e.StartAt < endOfDay &&
                    e.Status != "Deleted");

            if (calendarId.HasValue)
                query = query.Where(e => e.CalendarID == calendarId.Value);

            return await query
                .OrderBy(e => e.StartAt)
                .ToListAsync();
        }

        public static async Task<List<EventEntity>> GetUpcomingEventsAsync(int nurseId, int count = 3)
        {
            await using var db = new AppDbContext();
            DateTime now = DateTime.Now;
            int? calendarId = ResolveCalendarId(nurseId, null);

            IQueryable<EventEntity> query = db.Events
                .AsNoTracking()
                .Where(e =>
                    e.EndAt >= now &&
                    e.Status != "Deleted");

            if (calendarId.HasValue)
                query = query.Where(e => e.CalendarID == calendarId.Value);

            return await query
                .OrderBy(e => e.StartAt)
                .Take(count)
                .ToListAsync();
        }

        public static async Task<int> GetActiveEventCountAsync(int nurseId)
        {
            await using var db = new AppDbContext();
            int? calendarId = ResolveCalendarId(nurseId, null);

            IQueryable<EventEntity> query = db.Events
                .AsNoTracking()
                .Where(e => e.Status != "Deleted");

            if (calendarId.HasValue)
                query = query.Where(e => e.CalendarID == calendarId.Value);

            return await query.CountAsync();
        }
    }
}