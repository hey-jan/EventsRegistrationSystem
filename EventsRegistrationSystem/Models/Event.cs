using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventsRegistrationSystem.Models
{
    [Table("Event")]
    public class Event
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Range(1, int.MaxValue)]
        [Display(Name = "Event Code")]
        public int evCode { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Event Name")]
        public string evName { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Event Date")]
        public DateOnly evDate { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Event Venue")]
        public string evVenue { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 999999)]
        [Display(Name = "Registration Fee")]
        public decimal evFee { get; set; }

        public ICollection<Participant> Participants { get; set; } = new List<Participant>();
    }
}
