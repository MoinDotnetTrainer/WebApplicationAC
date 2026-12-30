using System.ComponentModel.DataAnnotations;

namespace WebApplicationAC.Models
{
    public class UsersModel
    {
        [Key]  // Id in my table and Auto increment
        public int Id { get; set; }



        [Required(ErrorMessage = "Name here")]
        public string Name { get; set; } // mandtory *

        [Required(ErrorMessage = "Email Required")]
        public string Email { get; set; }

        [Required(ErrorMessage = "whats ur password")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Whats ur Gender")]
        public string Gender { get; set; }
        [Required(ErrorMessage = "When u have born")]
        public DateTime Dob { get; set; }

        [Required(ErrorMessage = "Role Required")]
        public string Role { get; set; }

    }
}
