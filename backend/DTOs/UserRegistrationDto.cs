using System.ComponentModel.DataAnnotations;

namespace UserAuth.Api.DTOs
{
    public class UserRegistrationDto
    {
        [Required]
        public string Username { get; set; }

        [Required]
        [MinLength(6)]
        public string Password { get; set; }
    }
}