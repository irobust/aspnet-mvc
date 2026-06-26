using DemoWebApp.Validator;
using System.ComponentModel.DataAnnotations;

namespace DemoWebApp.Models
{
    public class GuestResponse
    {
        [Required]
        [Name]
        public string name { get; set; }

        [Required]
        [EmailAddress]
        public string email { get; set; }

        [Required]
        [StringLength(10, ErrorMessage ="Phone number longer than {1} characters")]
        [RegularExpression(@"[0-9]{1,10}")]
        public string phone { get; set; }
        
        public bool? willAttend { get; set; }
    }
}
