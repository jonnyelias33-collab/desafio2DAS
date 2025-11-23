using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace desafio2.Models
{
    public class Materia
    {
        [Key]
        public int MateriaId { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [StringLength(200)]
        public string Descripcion { get; set; }

        // Relación con Expediente
        public ICollection<Expediente> Expedientes { get; set; }
        public int Creditos { get; internal set; }
        public object? IdMateria { get; internal set; }
        public object? Codigo { get; internal set; }
    }
}
