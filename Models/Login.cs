/* 
PSEUDOCODE / PLAN (detailed):
- Problem: Controller's Login(Login login) action references 'login.Username' and 'login.Password' but no 'Login' type with those properties exists -> CS1061.
- Fix strategy: Add a simple model class named 'Login' in the project's Models namespace that defines the properties the controller expects.
  - Create class 'Login' in file 'Models\Login.cs'.
  - Add public properties:
    - string Username
    - string Password
  - Optionally add data annotation attributes for validation:
    - [Required] on both properties so ModelState.IsValid behaves as expected.
  - Use namespace 'ReportManagementSystem.Models' so existing controllers that reference 'Login' resolve correctly (assuming they use or reference that namespace).
- Result: The controller can access 'login.Username' and 'login.Password' and model binding will populate these properties from the request. This resolves CS1061.
*/

using System.ComponentModel.DataAnnotations;

namespace ReportManagementSystem.Models
{
    public class Login
    {
        [Required(ErrorMessage = "Username is required")]
        [Display(Name = "Username")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }
    }
}