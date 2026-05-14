using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagement.API.Models
{
    public class Member
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime JoinedDate { get; set; }

        public int PlanId { get; set; }

        [ForeignKey("PlanId")]
        public Plan Plan { get; set; }
    }
}