using System;
using System.ComponentModel.DataAnnotations;

namespace University.Models
{
    [MetadataType(typeof(StudentMetadata))]
    public partial class Student { }

    public class StudentMetadata
    {
        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(50, ErrorMessage = "Máximo 50 caracteres")]
        [Display(Name = "Apellido")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50, ErrorMessage = "Máximo 50 caracteres")]
        [Display(Name = "Nombre")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "El email es obligatorio")]
        [EmailAddress(ErrorMessage = "Formato de email inválido")]
        [Display(Name = "Correo")]
        public string Email { get; set; }

        [Required(ErrorMessage = "La fecha de matrícula es obligatoria")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de Matrícula")]
        public DateTime EnrollmentDate { get; set; }
    }
}