namespace desafio2.Models.ViewModels
{
    public class PromedioAlumnoViewModels
    {
        public int AlumnoId { get; set; }
        public string NombreCompleto { get; set; }
        public decimal Promedio { get; set; }
        public string NombreAlumno { get; internal set; }
    }
}
