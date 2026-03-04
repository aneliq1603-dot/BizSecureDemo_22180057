using System.ComponentModel.DataAnnotations;

namespace BizSecureDemo_22180057.ViewModels
{
    public class RegisterVm
    {
        [Required, EmailAddress]

        public string Email { get; set; } = string.Empty;

        [Required, MinLength(6)]

        public string Password { get; set; } = "";
    }
}
