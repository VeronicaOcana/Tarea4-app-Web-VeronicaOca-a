using hospitalarioOcaña.Data;
using hospitalarioOcaña.Models.Entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace hospitalarioOcaña.Controllers
{
    public class PacienteController : Controller
    {
        private readonly DatosDbContext _dbContext;

        public PacienteController(DatosDbContext dbContext)
        {
            _dbContext = dbContext;

        }

        public async Task<IActionResult> Index()
        {
            var entrenadores = await _dbContext.Paciente.ToListAsync();
            return View(entrenadores);
        }


        // Vista para CREAR nuevo 
        public IActionResult Nuevo()
        {
            return View();
        }


        /// Metodo POST para CREAR nuevo cliente
        [HttpPost]
        public async Task<IActionResult> Nuevo(PacienteModel paciente)
        {
            if (ModelState.IsValid)
            {
                _dbContext.Add(paciente);
                await _dbContext.SaveChangesAsync();

                TempData["Success"] = "El registro se creo exitosamente.";
                return RedirectToAction("Index");
            }
            return View(paciente);
        }


        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var paciente = await _dbContext.Paciente.FindAsync(id);
            if (paciente == null)
            {
                return NotFound();
            }
            return View(paciente);
        }

        /// Metodo POST para EDITAR un registro cliente
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, PacienteModel paciente)
        {
            if (id != paciente.PacienteId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var pacienteExistente = await _dbContext.Paciente.FindAsync(id);
                    if (pacienteExistente == null)
                    {
                        return NotFound();
                    }

                    // Actualizar campos
                    pacienteExistente.Nombre = paciente.Nombre;
                    pacienteExistente.Apellido = paciente.Apellido;
                    pacienteExistente.FechaNacimiento = paciente.FechaNacimiento;
                    pacienteExistente.Telefono = paciente.Telefono;

                    await _dbContext.SaveChangesAsync();

                    TempData["Success"] = "Datos actualizados exitosamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_dbContext.Paciente.Any(e => e.PacienteId == paciente.PacienteId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return View(paciente);
        }


        // Vista para ELIMINAR registro cliente

        public async Task<IActionResult> Eliminar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var paciente = await _dbContext.Paciente
                .FirstOrDefaultAsync(m => m.PacienteId == id);
            if (paciente == null)
            {
                return NotFound();
            }

            return View(paciente);
        }

        // Metodo POST para elimianr un registro cliente
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarTrue(int id)
        {
            var cliente = await _dbContext.Paciente.FindAsync(id);

            if (cliente == null)
            {
                return NotFound();
            }

            _dbContext.Paciente.Remove(cliente);
            await _dbContext.SaveChangesAsync();
            TempData["Success"] = "Registro eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }

    }
}
