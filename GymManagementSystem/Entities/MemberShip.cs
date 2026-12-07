using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagementSystem.Entities
{
    public class MemberShip:BaseEntity
    {
        public DateTime StartDate { get; set; } 

        public DateTime EndDate { get; set; }

        public Member Member { get; set; } = default!;

        public int MemberId { get; set; }

        public Plan Plan { get; set; } = default!;
        public int PlanId { get; set; }

        
        public string Status => StartDate > DateTime.Now ? "UpCominf" : EndDate > DateTime.UtcNow ? "Active" : "Expired";

    }
}
