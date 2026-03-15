using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EnrollmentPortalRazor.Pages
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public string Username { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public IActionResult OnPost()
        {
            Console.WriteLine($"USER:{Username} PASS:{Password}");

            if (Username?.Trim().ToLower() == "admin" && Password?.Trim() == "1234")
            {
                return RedirectToPage("/Index");
            }

            return Page();
        }
    }
}