using System.ComponentModel.DataAnnotations;

namespace BizSecureDemo_22180057.ViewModels
{
    public class LoginVm
    {
        [Required, EmailAddress]

        public string Email { get; set; } = string.Empty;

        [Required]

        public string Password { get; set; } = "";
    }
}