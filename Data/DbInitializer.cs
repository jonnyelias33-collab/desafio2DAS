using desafio2.Data;
using desafio2.Models;

namespace desafio2.Data
{
    public class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            if (context.Alumnos.Any()) return;

            var alumnos = new[]
            {
                new Alumno { Nombre = "Ash", Apellidos = "Ketchum" },
                new Alumno { Nombre = "Misty", Apellidos = "Williams" },
                new Alumno { Nombre = "Brock", Apellidos = "Harrison" }
            };
            context.Alumnos.AddRange(alumnos);

            var materias = new[]
            {
                new Materia { Nombre = "Programación 1", Creditos = 4 },
                new Materia { Nombre = "Matemáticas", Creditos = 3 },
                new Materia { Nombre = "Física", Creditos = 3 }
            };
            context.Materias.AddRange(materias);
            context.SaveChanges();

            var expedientes = new[]
            {
                new Expediente { AlumnoId = alumnos[0].AlumnoId, MateriaId = materias[0].MateriaId, NotaFinal = 85, Observaciones = "Buen desempeño" },
                new Expediente { AlumnoId = alumnos[0].AlumnoId, MateriaId = materias[1].MateriaId, NotaFinal = 78, Observaciones = "Puede mejorar" },
                new Expediente { AlumnoId = alumnos[1].AlumnoId, MateriaId = materias[0].MateriaId, NotaFinal = 92, Observaciones = "Excelente" }
            };
            context.Expedientes.AddRange(expedientes);
            context.SaveChanges();
        }
    }
}
