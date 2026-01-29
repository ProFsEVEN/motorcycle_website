using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using web2site.Models;
using web2site.Services;

namespace web2site.Pages
{
    public class IndexModel : PageModel
    {
        private readonly MotoService _service;

        public IndexModel(MotoService service)
        {
            _service = service;
        }

        public List<Motorcycle> Motorcycles { get; set; } = new();
        public List<string> Brands { get; set; } = new();
        
        [BindProperty(SupportsGet = true)]
        public string? SelectedBrand { get; set; } 

        public void OnGet()
        {
            Brands = _service.GetBrands();
            Motorcycles = _service.GetAll(SelectedBrand);
        }
    }
}