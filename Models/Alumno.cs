using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace desafio2.Models
{
    public class Alumno
    {
        [Key]
        public int AlumnoId { get; set; }

        [Required]
        [StringLength(100)]
        public string NombreCompleto { get; set; }

        [StringLength(50)]
        public string Grado { get; set; }

        // Relación con Expediente
        public ICollection<Expediente> Expedientes { get; set; }
        public string Nombre { get; internal set; }
        public string Apellidos { get; internal set; }
        public object? IdAlumno { get; internal set; }
        public object Apellido { get; internal set; }
    }
}
