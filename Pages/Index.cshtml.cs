using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EnrollmentPortalRazor.Models;
using EnrollmentPortalRazor.Services;

namespace EnrollmentPortalRazor.Pages
{
    public class IndexModel : PageModel
    {
        private readonly StudentService _studentService;

        public IndexModel(StudentService studentService)
        {
            _studentService = studentService;
        }

        [BindProperty]
        public Student Student { get; set; }

        public string Message { get; set; }

        public void OnGet()
        {

        }

        public void OnPost()
        {
            _studentService.SaveStudent(Student);

            Message = "Successfully Enrolled";
        }
    }
}