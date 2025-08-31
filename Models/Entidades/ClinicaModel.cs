using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hospitalarioOcaña.Models.Entidades
{
    public class ClinicaModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int clinicalId { get; set; }

        [Required(ErrorMessage = "Campo es Requerido")]
        [Display(Name = "Nombre Clinica")]
        public string nombreClinica { get; set; }

        [Required(ErrorMessage = "Campo es Requerido")]
        [Display(Name = "Direccion")]
        public string direccion { get; set; }

        [Required(ErrorMessage = "Campo es Requerido")]
        public string telefono { get; set; }

        [Required(ErrorMessage = "Campo es Requerido")]
        public string email { get; set; }
    }
}
