using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventsRegistrationSystem.Models
{
    [Table("Registration")]
    public class Registration
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Range(1, int.MaxValue)]
        [Display(Name = "Registration Code")]
        public int regCode { get; set; }

        [Range(1, int.MaxValue)]
        [Display(Name = "Participant ID")]
        public int partID { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Registration Date")]
        public DateOnly regDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 999999)]
        [Display(Name = "Fee Paid")]
        public decimal regFeePaid { get; set; }

        [Required]
        [StringLength(30)]
        [Display(Name = "Payment Mode")]
        public string regPMode { get; set; } = string.Empty;

        public Participant? Participant { get; set; }
    }
}
