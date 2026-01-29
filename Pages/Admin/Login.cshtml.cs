using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace web2site.Pages.Admin
{
    public class LoginModel : PageModel
    {
        private const string AdminUsername = "admin";
        private const string AdminPassword = "motopost123";
        
        [BindProperty]
        public string Username { get; set; } = string.Empty;
        
        [BindProperty]
        public string Password { get; set; } = string.Empty;
        
        public string ErrorMessage { get; set; } = string.Empty;

        public void OnGet()
        {
            if (HttpContext.Session.GetString("IsAdmin") == "true")
            {
                Response.Redirect("/Admin/Index");
            }
        }

        public IActionResult OnPost()
        {
            if (Username == AdminUsername && Password == AdminPassword)
            {
                HttpContext.Session.SetString("IsAdmin", "true");
                return RedirectToPage("/Admin/Index");
            }
            
            ErrorMessage = "Kullanıcı adı veya şifre hatalı!";
            return Page();
        }
    }
}

