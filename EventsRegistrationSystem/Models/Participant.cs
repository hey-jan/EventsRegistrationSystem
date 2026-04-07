using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventsRegistrationSystem.Models
{
    [Table("Participants")]
    public class Participant
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Range(1, int.MaxValue)]
        [Display(Name = "Participant ID")]
        public int partID { get; set; }

        [Range(1, int.MaxValue)]
        [Display(Name = "Event Code")]
        public int evCode { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "First Name")]
        public string partFName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Display(Name = "Last Name")]
        public string partLName { get; set; } = string.Empty;

        [Column(TypeName = "decimal(5,2)")]
        [Range(0, 1)]
        [Display(Name = "Discount Rate")]
        public decimal partDRate { get; set; }

        public Event? Event { get; set; }

        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();

        [NotMapped]
        public string FullName => $"{partFName} {partLName}";
    }
}
