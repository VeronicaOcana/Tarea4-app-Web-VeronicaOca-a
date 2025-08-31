using hospitalarioOcaña.Data;
using hospitalarioOcaña.Models.Entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace hospitalarioOcaña.Controllers
{
    public class ClinicaController : Controller
    {
        private readonly DatosDbContext _dbContext;

        public ClinicaController(DatosDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IActionResult> Index()
        {
            var clinica = await _dbContext.Clinica.ToListAsync();
            return View(clinica);
        }

        // Vista para CREAR nuevo cliente
        public IActionResult Nuevo()
        {
            return View();
        }


        /// Metodo POST para CREAR nuevo cliente
        [HttpPost]
        public async Task<IActionResult> Nuevo(ClinicaModel clinica)
        {
            if (ModelState.IsValid)
            {
                _dbContext.Add(clinica);
                await _dbContext.SaveChangesAsync();

                TempData["Success"] = "El registro se creo exitosamente.";
                return RedirectToAction("Index");
            }
            return View(clinica);
        }

        /// Vista para EDITAR un cliente
        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clinica = await _dbContext.Clinica.FindAsync(id);
            if (clinica == null)
            {
                return NotFound();
            }
            return View(clinica);
        }

        /// Metodo POST para EDITAR un registro cliente
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, ClinicaModel clinica)
        {
            if (id != clinica.clinicalId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var clinicaExistente = await _dbContext.Clinica.FindAsync(id);
                    if (clinicaExistente == null)
                    {
                        return NotFound();
                    }

                    // Actualizar campos
                    clinicaExistente.nombreClinica = clinica.nombreClinica;
                    clinicaExistente.direccion = clinica.direccion;
                    clinicaExistente.telefono = clinica.telefono;
                    clinicaExistente.email = clinica.email;

                    await _dbContext.SaveChangesAsync();

                    TempData["Success"] = "Datos actualizados exitosamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_dbContext.Clinica.Any(e => e.clinicalId == clinica.clinicalId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return View(clinica);
        }


        // Vista para ELIMINAR registro cliente

        public async Task<IActionResult> Eliminar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clinica = await _dbContext.Clinica
                .FirstOrDefaultAsync(m => m.clinicalId == id);
            if (clinica == null)
            {
                return NotFound();
            }

            return View(clinica);
        }

        // Metodo POST para elimianr un registro 
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarTrue(int id)
        {
            var clinica = await _dbContext.Clinica.FindAsync(id);

            if (clinica == null)
            {
                return NotFound();
            }

            _dbContext.Clinica.Remove(clinica);
            await _dbContext.SaveChangesAsync();
            TempData["Success"] = "Registro eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}
