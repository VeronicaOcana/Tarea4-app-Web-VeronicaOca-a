using Microsoft.EntityFrameworkCore;
using hospitalarioOcaña.Models.Entidades;
namespace hospitalarioOcaña.Data
{
    public class DatosDbContext : DbContext
    {
        public DatosDbContext(DbContextOptions op) : base(op)
        {

        }
        public DbSet<PacienteModel> Paciente { get; set; }
        public DbSet<DoctorModel> Doctor { get; set; }
        public DbSet<CitasModel> Citas { get; set; }
        public DbSet<EspecialidadModel> Especialidad{ get; set; }
        public DbSet<ClinicaModel> Clinica{ get; set; }
    }
}
