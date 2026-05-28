using System.ComponentModel.DataAnnotations;

namespace University.Models
{
    [MetadataType(typeof(EnrollmentMetadata))]
    public partial class Enrollment { }

    public class EnrollmentMetadata
    {
        [Required(ErrorMessage = "La nota es obligatoria")]
        [Range(0, 20, ErrorMessage = "La nota debe estar entre 0 y 20")]
        [Display(Name = "Nota")]
        public decimal Grade { get; set; }

        [Required(ErrorMessage = "El curso es obligatorio")]
        [Display(Name = "Curso")]
        public int CourseID { get; set; }

        [Required(ErrorMessage = "El estudiante es obligatorio")]
        [Display(Name = "Estudiante")]
        public int StudentID { get; set; }
    }
}