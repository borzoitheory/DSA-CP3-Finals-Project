using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanaagClinicManagement.DatabaseSyst.Entity_Classes
{
    public class Feedback
    {
        [Table("Feedbacks")]
        public class Feedbacks
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int FeedbackID { get; set; }

            [MaxLength(200)]
            public string Form { get; set; } = string.Empty;

            [MaxLength(500)]
            public string FormLink { get; set; } = string.Empty;

            [MaxLength(500)]
            public string QuickResponseCode { get; set; } = string.Empty;
        }
    }
}
