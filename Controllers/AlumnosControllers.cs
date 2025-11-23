using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using desafio2.Data;
using desafio2.Models.ViewModels;
using System.Linq;
using System.Threading.Tasks;
using ColegioSanJose.Data;

namespace desafio2.Controllers
{
    public class AlumnosControllers : Controller
    {
        private readonly ColegioContext _context;

        public AlumnosControllers(ColegioContext context)
        {
            _context = context;
        }

        // Acción para mostrar el promedio de notas por alumno
        public async Task<IActionResult> Promedios()
        {
            var promedios = await _context.Expedientes
                .Include(e => e.Alumno)
                .GroupBy(e => e.Alumno.NombreCompleto)
                .Select(g => new PromedioAlumnoViewModels
                {
                    NombreAlumno = g.Key,
                    Promedio = g.Average(e => e.NotaFinal)
                })
                .ToListAsync();

            return View(promedios);
        }
    }
}
