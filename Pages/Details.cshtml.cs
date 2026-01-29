using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using web2site.Services; 
using web2site.Models;   

namespace web2site.Pages 
{
    public class DetailsModel : PageModel
    {
        private readonly MotoService _service;
        public Motorcycle Moto { get; set; } = null!;

        public DetailsModel(MotoService service) => _service = service;

        public IActionResult OnGet(string id)
        {
            var result = _service.GetById(id);
            if (result == null) return NotFound();
            Moto = result;
            return Page();
        }
    }
}