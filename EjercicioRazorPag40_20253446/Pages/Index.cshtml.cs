using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjercicioRazorPag40_20253446.Pages;

public class IndexModel : PageModel
{
    public DateTime FechaBase { get; set; } = new DateTime(2026, 5, 20);
    public DateTime FechaActual { get; set; }
    public int DiferenciaDias { get; set; }

    public void OnGet()
    {
        FechaActual = DateTime.Now;
        DiferenciaDias = (FechaActual.Date - FechaBase.Date).Days;
    }
}
