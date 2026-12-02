using System.ComponentModel.DataAnnotations;

namespace OnlineRetailStore3.Models
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        [Required, MaxLength(50)]
        public string RoleName { get; set; } // Admin / Customer[cite: 2]

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
