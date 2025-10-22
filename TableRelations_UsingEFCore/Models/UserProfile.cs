using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TableRelations_UsingEFCore.Models
{
    public class UserProfile
    {
        [Key, ForeignKey("User")]
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string Password { get; set; }

        public User User { get; set; }
    }
}
