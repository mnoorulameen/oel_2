using System;
using System.ComponentModel.DataAnnotations;

namespace LifeLine.Models
{
    public class Drive
    {
        [Key]
        public int DriveID { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Drive Date")]
        public DateTime DriveDate { get; set; }

        [Required]
        [StringLength(50)]
        public string City { get; set; }

        [Required]
        [StringLength(150)]
        public string Venue { get; set; }

        [Required]
        [StringLength(100)]
        public string Organizer { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Time")]
        public string DriveTime { get; set; }

        [Display(Name = "Target Units")]
        public int TargetUnits { get; set; }

        [Display(Name = "Registered")]
        public int RegisteredCount { get; set; }
    }
}
