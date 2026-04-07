using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EventsRegistrationSystem.ViewModels
{
    public class RegistrationFormViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Registration code is required.")]
        [Display(Name = "Registration Code")]
        public int regCode { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Participant is required.")]
        [Display(Name = "Participant")]
        public int? partID { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Registration Date")]
        public DateOnly? regDate { get; set; }

        [Required]
        [StringLength(30)]
        [Display(Name = "Payment Mode")]
        public string regPMode { get; set; } = string.Empty;

        [Display(Name = "Fee Paid")]
        public decimal regFeePaid { get; set; }

        public List<SelectListItem> Participants { get; set; } = [];
    }
}
