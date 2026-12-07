namespace GymManagementSystem.ViewModels.MemberViewModels
{
    public class MemberDetailsViewModel: MemberViewModel
    {

        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Gender { get; set; } = default!;
        public string DateOfBirth {  get; set; } = default!;
        public string Address { get; set; } = default!;

        public string? PlanName {  get; set; }

        public string? MembershipStatus { get; set; }
        public string? MembershipStartDate { get; set; }
        public string? MembershipEndtDate { get; set; }
    }
}
