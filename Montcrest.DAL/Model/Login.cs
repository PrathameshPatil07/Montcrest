using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Montcrest.DAL.Model
{
    public class Login
    {
        [Key]
        [Required]
        public string username { get; set; }
        [Required]
        public string password { get; set; }
    }
}
