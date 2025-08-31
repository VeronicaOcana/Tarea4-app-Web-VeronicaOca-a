using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hospitalarioOcaña.Models.Entidades
{
    [Table("Especialidad")]
    public class EspecialidadModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int especialidadId { get; set; }

        [Display(Name = "Tipo Especialidad")]
        [Required(ErrorMessage = "Campo es Requerido")]
        public string tipoEspecialidad { get; set; }

        [Required(ErrorMessage = "Campo es Requerido")]
        [Display(Name = "Fecha de grado")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy-MM-ddTHH:mm}")]
        [Column(TypeName = "timestamp")]
        public DateTime fechaGrado { get; set; }

        [Display(Name = "Nota de Grado")]
        public string notaGrado { get; set; }

        [Display(Name = "Se puede eliminar ?")]
        public bool isDelete { get; set; }
    }
}
