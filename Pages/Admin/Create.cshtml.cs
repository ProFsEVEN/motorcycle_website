using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using web2site.Models;
using web2site.Services;

namespace web2site.Pages.Admin
{
    public class CreateModel : PageModel
    {
        private readonly MotoService _service;

        [BindProperty]
        public Motorcycle NewMoto { get; set; } = new();

        public CreateModel(MotoService service) => _service = service;

        public IActionResult OnGet()
        {
            // Giriş kontrolü
            if (HttpContext.Session.GetString("IsAdmin") != "true")
            {
                return RedirectToPage("/Admin/Login");
            }
            return Page();
        }

        public IActionResult OnPost()
        {
            
            ModelState.Remove("NewMoto.Id");

            if (!ModelState.IsValid)
            {
                // Eğer hata varsa sayfayı tekrar göster 
                return Page();
            }

            // Resim alanı boşsa varsayılan bir resim atayalım 
            if (string.IsNullOrEmpty(NewMoto.ImageUrl))
            {
                NewMoto.ImageUrl = "https://placehold.co/600x400?text=Resim+Yok";
            }

            _service.Create(NewMoto);
            return RedirectToPage("/Index");
        }
    }
}