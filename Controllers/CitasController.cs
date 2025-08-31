using hospitalarioOcaña.Data;
using hospitalarioOcaña.Models.Entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace hospitalarioOcaña.Controllers
{
    public class CitasController : Controller
    {
        
    
private readonly DatosDbContext _context; // Cambia por el nombre de tu DbContext

        public CitasController(DatosDbContext context)
        {
            _context = context;
        }

        // GET: Citas
        public async Task<IActionResult> Index()
        {
            var citas = await _context.Citas
                .Include(c => c.Paciente)  // Cambia a la propiedad de navegación
                .Include(c => c.Doctor)    // Cambia a la propiedad de navegación
                .ToListAsync();
            return View(citas);
        }

        // GET: Citas/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Pacientes = new SelectList(
                await _context.Paciente.ToListAsync(),
                "PacienteId",
                "Nombre"
            );

            ViewBag.Doctores = new SelectList(
                await _context.Doctor.ToListAsync(),
                "DoctorId",
                "Nombre"
            );

            return View();
        }

        // POST: Citas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CitasModel cita)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(cita);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Cita creada exitosamente";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al guardar: " + ex.Message);
                }
            }

            // Recargar dropdowns en caso de error
            ViewBag.Pacientes = new SelectList(
                await _context.Paciente.ToListAsync(),
                "PacienteId",
                "Nombre",
                cita.PacienId
            );

            ViewBag.Doctores = new SelectList(
                await _context.Doctor.ToListAsync(),
                "DoctorId",
                "Nombre",
                cita.DoctorId
            );

            return View(cita);
        }

        // GET: Citas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cita = await _context.Citas.FindAsync(id);
            if (cita == null)
            {
                return NotFound();
            }

            ViewBag.Pacientes = new SelectList(
                await _context.Paciente.ToListAsync(),
                "PacienteId",
                "Nombre",
                cita.PacienId
            );

            ViewBag.Doctores = new SelectList(
                await _context.Doctor.ToListAsync(),
                "DoctorId",
                "Nombre",
                cita.DoctorId
            );

            return View(cita);
        }

        // POST: Citas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CitasModel cita)
        {
            if (id != cita.CitasId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var citaExistente = await _context.Citas.FindAsync(id);
                    if (citaExistente == null)
                    {
                        return NotFound();
                    }

                    citaExistente.PacienId = cita.PacienId;
                    citaExistente.DoctorId = cita.DoctorId;
                    citaExistente.FechaCita = cita.FechaCita;
                    citaExistente.Motivo = cita.Motivo;
                    citaExistente.Estado = cita.Estado;

                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Cita actualizada exitosamente";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CitaExists(cita.CitasId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al actualizar: " + ex.Message);
                }
            }

            ViewBag.Pacientes = new SelectList(
                await _context.Paciente.ToListAsync(),
                "PacienteId",
                "Nombre",
                cita.PacienId
            );

            ViewBag.Doctores = new SelectList(
                await _context.Doctor.ToListAsync(),
                "DoctorId",
                "Nombre",
                cita.DoctorId
            );

            return View(cita);
        }

        // GET: Citas/Delete/5
        // GET: Citas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cita = await _context.Citas
                .Include(c => c.Paciente)    // Cambia a la propiedad de navegación
                .Include(c => c.Doctor)      // Cambia a la propiedad de navegación
                .FirstOrDefaultAsync(m => m.CitasId == id);

            if (cita == null)
            {
                return NotFound();
            }

            return View(cita);
        }

        // POST: Citas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var cita = await _context.Citas.FindAsync(id);
                if (cita != null)
                {
                    _context.Citas.Remove(cita);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Cita eliminada exitosamente";
                }
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al eliminar: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        private bool CitaExists(int id)
        {
            return _context.Citas.Any(e => e.CitasId == id);
        }
    } 
}
