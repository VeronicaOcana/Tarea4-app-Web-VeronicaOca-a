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
        public DoctorModel? Doctor { get; set; }  

        [ForeignKey("Clinica")]
        [Display(Name = "Clinica")]
        [Required(ErrorMessage = "Debe seleccionar una Clinica")]
        public int clinicaId { get; set; }
        public ClinicaModel? Clinica { get; set; }

        [Display(Name = "Fecha y Hora de Cita")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy-MM-ddTHH:mm}")]
        public DateTime FechaCita { get; set; }

        public string Motivo { get; set; }
        public string Estado { get; set; }
    }
}
