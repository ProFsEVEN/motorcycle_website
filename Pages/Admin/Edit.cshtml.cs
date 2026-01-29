using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using web2site.Models;
using web2site.Services;

namespace web2site.Pages.Admin
{
    public class EditModel : PageModel
    {
        private readonly MotoService _service;

        [BindProperty]
        public Motorcycle Moto { get; set; } = new();

        public EditModel(MotoService service) => _service = service;

        public IActionResult OnGet(string id)
        {
            // Giriş kontrolü
            if (HttpContext.Session.GetString("IsAdmin") != "true")
            {
                return RedirectToPage("/Admin/Login");
            }
            
            var existing = _service.GetById(id);
            if (existing == null) return NotFound();
            
            Moto = existing;
            return Page();
        }

        public IActionResult OnPost()
{
    ModelState.Remove("Moto.Id");

    if (!ModelState.IsValid) return Page();
    
    // ID kontrolü ekliyoruz (Hata vermemesi için)
    if (Moto.Id == null) return NotFound();

    _service.Update(Moto.Id, Moto);

    return RedirectToPage("/Admin/Index");
}
    }
}