using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Smart_ATS.BLL.ViewModel
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email Requried")]
        [EmailAddress]
        public required string Email { get; set; }
        [DataType(DataType.Password)]
        [Required]
        public required string Password { get; set; }
        [Display(Name = "Remember Me")]
        public bool RememberMe { get; set; }
    }
}
