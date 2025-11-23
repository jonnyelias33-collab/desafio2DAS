using ColegioSanJose.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace ColegioSanJose.Controllers
{
    public class ReportesController : Controller
    {
        private readonly ColegioContext _context;

        public ReportesController(ColegioContext context)
        {
            _context = context;
        }

        // Acción que genera el promedio por alumno
        public async Task<IActionResult> PromedioPorAlumno()
        {
            var promedios = await _context.Expedientes
                .Include(e => e.Alumno)
                .GroupBy(e => new { e.Alumno.IdAlumno, e.Alumno.Nombre, e.Alumno.Apellido })
                .Select(g => new
                {
                    Alumno = g.Key.Nombre + " " + g.Key.Apellido,
                    Promedio = g.Average(x => x.NotaFinal)
                })
                .ToListAsync();

            return View(promedios);
        }
    }
}