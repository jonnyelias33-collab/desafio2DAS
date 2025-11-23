using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace desafio2.Models
{
    public class Expediente
    {
        [Key]
        public int ExpedienteId { get; set; }

        [Required]
        public int AlumnoId { get; set; }

        [Required]
        public int MateriaId { get; set; }

        [Range(0, 10)]
        public decimal NotaFinal { get; set; }

        [StringLength(200)]
        public required string Observaciones { get; set; }

        // Relaciones
        [ForeignKey("AlumnoId")]
        public required Alumno Alumno { get; set; }

        [ForeignKey("MateriaId")]
        public required Materia Materia { get; set; }
        public object? IdExpediente { get; internal set; }
        public object? IdAlumno { get; internal set; }
        public object? IdMateria { get; internal set; }
    }
}
