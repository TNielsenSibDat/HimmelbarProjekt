using System.ComponentModel.DataAnnotations;

namespace HimmelbarProjekt.Models
{
    public class UserModel
    {
        [Required]
        public int userId { get; set; }
        [Required]
        public string username { get; set; }
        [Required]
        public string password { get; set; }

        [Required]
        public string role { get; set; } = "User";


    }
}
