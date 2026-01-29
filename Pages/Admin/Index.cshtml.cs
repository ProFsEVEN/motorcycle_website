using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using web2site.Models;
using web2site.Services;

namespace web2site.Pages.Admin
{
    public class IndexModel : PageModel
    {
        private readonly MotoService _service;
        
        // Listeyi view tarafına göndermek için property
        public List<Motorcycle> MotorcycleList { get; set; } = new();

        public IndexModel(MotoService service)
        {
            _service = service;
        }

        public IActionResult OnGet()
        {
            // Giriş kontrolü
            if (HttpContext.Session.GetString("IsAdmin") != "true")
            {
                return RedirectToPage("/Admin/Login");
            }
            
            // Sayfa açılınca tüm motorları getir
            MotorcycleList = _service.GetAll();
            return Page();
        }

        // Silme butonu tıklandığında çalışır
        public IActionResult OnPostDelete(string id)
        {
            _service.Remove(id);
            return RedirectToPage(); // Sayfayı yenile
        }
        
        // Çıkış butonu tıklandığında çalışır
        public IActionResult OnPostLogout()
        {
            HttpContext.Session.Clear();
            return RedirectToPage("/Index");
        }
    }
}