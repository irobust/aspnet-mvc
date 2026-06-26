using System.ComponentModel.DataAnnotations;

namespace DemoWebApp.Validator
{
    public class NameAttribute : RegularExpressionAttribute
    {
        public NameAttribute() : base(@"^[a-zA-Z]+ [a-zA-Z]+$")
        {
            ErrorMessage = "Invalid Name";
        }
    }
}
