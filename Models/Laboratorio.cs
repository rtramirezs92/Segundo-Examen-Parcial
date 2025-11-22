using System.ComponentModel.DataAnnotations;

namespace LaboratoriosCampusTech.Models
{
    public class Laboratorio
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [MinLength(3, ErrorMessage = "Mínimo 3 caracteres")]
        public string NombreProfesor { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Correo no válido")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@campus\.edu$",
           ErrorMessage = "El correo debe pertenecer al dominio @campus.edu")]
        public string CorreoInstitucional { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe seleccionar un laboratorio")]
        public string NombreLaboratorio { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha es obligatoria")]
        [DataType(DataType.Date)]
        public DateTime FechaReserva { get; set; }

        [Required]
        [DataType(DataType.Time)]
        public TimeSpan HoraInicio { get; set; }

        [Required]
        [DataType(DataType.Time)]
        public TimeSpan HoraFin { get; set; }

        [Required]
        [StringLength(200, MinimumLength = 5,
            ErrorMessage = "Debe tener entre 5 y 200 caracteres")]
        public string Motivo { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^RES-\d{3}$",
            ErrorMessage = "Formato inválido. Use RES-### (ej. RES-001)")]
        public string CodigoReserva { get; set; } = string.Empty;

    }
}
