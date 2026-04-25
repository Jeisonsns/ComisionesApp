using ComisionesApp.Models;
using ComisionesApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ComisionesApp.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ITasaService _tasaService;

        public IndexModel(ITasaService tasaService)
        {
            _tasaService = tasaService;
        }

        [BindProperty]
        public ComisionRequest Solicitud { get; set; } = new();

        public List<SelectListItem> Paises { get; set; } = new();
        public decimal? ComisionCalculada { get; set; }
        public decimal? TasaAplicada { get; set; }

        public void OnGet()
        {
            CargarPaises();
        }

        public IActionResult OnPost()
        {
            CargarPaises();

            if (!ModelState.IsValid)
                return Page();

            TasaAplicada = _tasaService.ObtenerTasa(Solicitud.Pais!);
            ComisionCalculada = _tasaService.CalcularComision(Solicitud.MontoVentas, Solicitud.Pais!);

            return Page();
        }

        private void CargarPaises()
        {
            Paises = _tasaService.ObtenerPaises()
                .Select(p => new SelectListItem { Value = p, Text = p })
                .ToList();
        }
    }
}
