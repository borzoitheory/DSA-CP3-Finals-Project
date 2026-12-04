using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanaagClinicManagement.DatabaseSyst.Entity_Classes
{
    public class Reminder
    {
        [Table("Reminders")]
        public class Reminders
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int ReminderID { get; set; }

            public int? EventID { get; set; }

            public DateTime RemindAt { get; set; }

            [MaxLength(100)]
            public string MethodChoice { get; set; } = string.Empty;

            [ForeignKey(nameof(EventID))]
            public virtual Event Event { get; set; }
        }
    }
}
