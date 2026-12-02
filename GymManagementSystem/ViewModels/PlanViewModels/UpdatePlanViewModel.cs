using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.PlanViewModels
{
    public class UpdatePlanViewModel
    {

        [Display(Name ="Plan")]
        public string PlanName { get; set; } = default!;

        [Required(ErrorMessage = "Description is Requires")]
        [StringLength(100,MinimumLength =5, ErrorMessage = "Description Must be between 5 and 100")]
        public string Description { get; set; }=default!;

        [Required(ErrorMessage ="Price is required")]
        [Range(0.1, 10000, ErrorMessage = "Price should be between 0.1 and10000 ")]
        [Display(Name ="price[EGP]")]
        public decimal Price {  get; set; }

        [Required(ErrorMessage ="Duration Days is required")]
        [Range(1, 365, ErrorMessage = "Duration days must be between 1 and 365")]
        [Display(Name ="Duration[in days]")]
        public int DurationDays {  get; set; }

    }
}
