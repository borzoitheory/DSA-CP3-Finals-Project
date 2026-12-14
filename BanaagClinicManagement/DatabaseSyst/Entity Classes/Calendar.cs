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
    [Table("Calendars")]
    public class Calendar
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CalendarID { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string EventDescription { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        [MaxLength(100)]
        public string TimeZone { get; set; } = string.Empty;

        public virtual ICollection<Event> Events { get; set; } = new List<Event>();
        public int NurseID { get; internal set; }

        public static implicit operator Calendar(Main_Classes.Calendar_and_Events.Calendar v)
        {
            throw new NotImplementedException();
        }
    }
}
