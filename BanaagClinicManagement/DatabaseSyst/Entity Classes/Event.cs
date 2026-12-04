using BanaagClinicManagement.Main_Classes.Calendar_and_Events;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanaagClinicManagement.DatabaseSyst.Entity_Classes
{
    public class Event
    {
        [Table("Events")]
        public class Events
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int EventID { get; set; }

            public int? CalendarID { get; set; }

            [Required]
            [MaxLength(200)]
            public string Title { get; set; } = string.Empty;

            [MaxLength(500)]
            public string EventDescription { get; set; } = string.Empty;

            [MaxLength(200)]
            public string Location { get; set; } = string.Empty;

            public bool IsRecurring { get; set; }

            [MaxLength(200)]
            public string RecurrenceRule { get; set; } = string.Empty;

            [MaxLength(100)]
            public string EventType { get; set; } = string.Empty;

            public DateTime StartAt { get; set; }

            public DateTime EndAt { get; set; }

            [MaxLength(50)]
            public string Status { get; set; } = string.Empty;

            public DateTime CreatedAt { get; set; }

            public DateTime UpdatedAt { get; set; }

            [ForeignKey(nameof(CalendarID))]
            public virtual Calendar Calendar { get; set; }

            public virtual ICollection<Reminder> Reminders { get; set; } = new List<Reminder>();
        }
    }
}
