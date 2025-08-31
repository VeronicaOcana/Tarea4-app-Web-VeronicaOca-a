using hospitalarioOcaña.Data;
using hospitalarioOcaña.Models.Entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace hospitalarioOcaña.Controllers
{
    public class EspecialidadController : Controller
    {
        private readonly DatosDbContext _dbContext;

        public EspecialidadController(DatosDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IActionResult> Index()
        {
            var especialidades = await _dbContext.Especialidad
                .Where(e => !e.isDelete) // Solo mostrar registros no eliminados
                .ToListAsync();
            return View(especialidades);
        }

        // Vista para CREAR nueva especialidad
        public IActionResult Nuevo()
        {
            return View();
        }

        // Método POST para CREAR nueva especialidad
        [HttpPost]
        [ValidateAntiForgeryToken] // Faltaba este atributo
        public async Task<IActionResult> Nuevo(EspecialidadModel especialidad)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Asignar valores por defecto si es necesario
                    especialidad.isDelete = false;

                    _dbContext.Add(especialidad);
                    await _dbContext.SaveChangesAsync();

                    TempData["Success"] = "El registro se creó exitosamente.";
                    return RedirectToAction(nameof(Index)); // Mejor usar nameof
                }

                // Si el modelo no es válido, regresar a la vista con errores
                return View(especialidad);
            }
            catch (DbUpdateException ex)
            {
                // Log del error (en producción usar ILogger)
                ModelState.AddModelError("", "Error al guardar en la base de datos: " + ex.Message);
                return View(especialidad);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error inesperado: " + ex.Message);
                return View(especialidad);
            }
        }

        // Vista para EDITAR una especialidad
        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }

            var especialidad = await _dbContext.Especialidad.FindAsync(id);
            if (especialidad == null || especialidad.isDelete)
            {
                return NotFound();
            }
            return View(especialidad);
        }

        // Método POST para EDITAR un registro
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, EspecialidadModel especialidad)
        {
            if (id != especialidad.especialidadId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var especialidadExistente = await _dbContext.Especialidad.FindAsync(id);
                    if (especialidadExistente == null || especialidadExistente.isDelete)
                    {
                        return NotFound();
                    }

                    // Actualizar solo los campos permitidos (evitar overposting)
                    especialidadExistente.tipoEspecialidad = especialidad.tipoEspecialidad;
                    especialidadExistente.fechaGrado = especialidad.fechaGrado;
                    especialidadExistente.notaGrado = especialidad.notaGrado;
                    // isDelete no se actualiza aquí para evitar que el usuario lo modifique directamente

                    await _dbContext.SaveChangesAsync();

                    TempData["Success"] = "Datos actualizados exitosamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await EspecialidadExists(especialidad.especialidadId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return View(especialidad);
        }

        // Vista para ELIMINAR registro (eliminación suave)
        public async Task<IActionResult> Eliminar(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }

            var especialidad = await _dbContext.Especialidad
                .FirstOrDefaultAsync(m => m.especialidadId == id && !m.isDelete);

            if (especialidad == null)
            {
                return NotFound();
            }

            return View(especialidad);
        }

        // Método POST para eliminar un registro (eliminación suave)
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            try
            {
                var especialidad = await _dbContext.Especialidad.FindAsync(id);
                if (especialidad == null)
                {
                    return NotFound();
                }

                // Eliminación suave en lugar de física
                especialidad.isDelete = true;
                await _dbContext.SaveChangesAsync();

                TempData["Success"] = "Registro eliminado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al eliminar el registro: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        // Método helper para verificar existencia
        private async Task<bool> EspecialidadExists(int id)
        {
            return await _dbContext.Especialidad.AnyAsync(e => e.especialidadId == id && !e.isDelete);
        }
    }
}