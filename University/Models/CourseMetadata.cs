using System.ComponentModel.DataAnnotations;

namespace University.Models
{
    [MetadataType(typeof(CourseMetadata))]
    public partial class Course { }

    public class CourseMetadata
    {
        [Required(ErrorMessage = "El título es obligatorio")]
        [StringLength(50, ErrorMessage = "Máximo 50 caracteres")]
        [Display(Name = "Título")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Los créditos son obligatorios")]
        [Range(1, 10, ErrorMessage = "Los créditos deben estar entre 1 y 10")]
        [Display(Name = "Créditos")]
        public int Credits { get; set; }
    }
}