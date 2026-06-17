using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Montcrest.DAL.Model
{
    public class User
    {
        [Required]
        public string fullname { get; set; }

        [Key]
        [Required]
        [MinLength(6, ErrorMessage = "Username must be at least 6 characters long.")]
        public string username { get; set; }

        [Required]
        [RegularExpression(
            @"^(?=.*[!@#$%^&*(),.?""{}|<>]).{8,}$",
            ErrorMessage = "Password must be at least 8 characters long and contain at least one special character."
        )]
        public string password { get; set; }
    }
}
