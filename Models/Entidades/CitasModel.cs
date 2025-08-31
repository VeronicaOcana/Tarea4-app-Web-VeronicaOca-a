using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hospitalarioOcaña.Models.Entidades
{
    public class CitasModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CitasId { get; set; }

        [ForeignKey("Paciente")]
        [Display(Name = "Paciente")]
        [Required(ErrorMessage = "Debe seleccionar un paciente")]
        public int PacienId { get; set; }
        public PacienteModel? Paciente { get; set; }

        [ForeignKey("Doctor")]
        [Display(Name = "Doctor")]
        [Required(ErrorMessage = "Debe seleccionar un doctor")]
        public int DoctorId { get; set; }
        public DoctorModel? Doctor { get; set; }  // Cambiado de "Entrenador" a "Doctor"

        [Display(Name = "Fecha de Cita")]
        [Column(TypeName = "date")]
        public DateTime FechaCita { get; set; }

        public string Motivo { get; set; }
        public string Estado { get; set; }
    }
}
