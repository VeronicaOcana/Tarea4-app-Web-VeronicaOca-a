using hospitalarioOcaña.Data;
using hospitalarioOcaña.Models.Entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace hospitalarioOcaña.Controllers
{
    public class DoctorController : Controller
    {
        private readonly DatosDbContext _dbContext;

        public DoctorController(DatosDbContext dbContext)
        {
            _dbContext = dbContext;

        }

        public async Task<IActionResult> Index()
        {
            var doctor = await _dbContext.Doctor.Include(m=> m.Especialidad).ToListAsync();
            return View(doctor);
        }


        // Vista para CREAR nuevo 
        public async Task<IActionResult> Nuevo()
        {
            try
            {
                var especialidad = await _dbContext.Especialidad.ToListAsync();
                ViewBag.Especialidad = new SelectList(
                    especialidad,
                    "especialidadId",
                    "tipoEspecialidad"
                );

                return View();
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al cargar las membresías";
                return RedirectToAction("Index");
            }
        }
 

        /// Metodo POST para CREAR nuevo cliente
        [HttpPost]
        public async Task<IActionResult> Nuevo(DoctorModel doctor)
        {
            if (ModelState.IsValid)
            {
                _dbContext.Add(doctor);
                await _dbContext.SaveChangesAsync();

                TempData["Success"] = "El registro se creo exitosamente.";
                return RedirectToAction("Index");
            }
            return View(doctor);
        }


        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doctor = await _dbContext.Doctor.Include(m=>m.Especialidad).FirstOrDefaultAsync(m=>m.especialidadId==id);
            if (doctor == null)
            {
                return NotFound();
            }

            var especialidad = await _dbContext.Especialidad.ToListAsync();
            ViewBag.Especialidad = new SelectList(especialidad, "especialidadId", "tipoEspecialidad", doctor.especialidadId);

            return View(doctor);
        }

        /// Metodo POST para EDITAR un registro cliente
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, DoctorModel doctor)
        {
            if (id != doctor.DoctorId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var doctorExistente = await _dbContext.Doctor.FindAsync(id);
                    if (doctorExistente == null)
                    {
                        return NotFound();
                    }

                    // Actualizar campos
                    doctorExistente.Nombre = doctor.Nombre;
                    doctorExistente.Apellido = doctor.Apellido;
                    doctorExistente.especialidadId = doctor.especialidadId;
                    doctorExistente.Telefono = doctor.Telefono;

                    await _dbContext.SaveChangesAsync();

                    TempData["Success"] = "Datos actualizados exitosamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_dbContext.Doctor.Any(e => e.DoctorId == doctor.DoctorId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return View(doctor);
        }


        // Vista para ELIMINAR registro cliente

        public async Task<IActionResult> Eliminar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var paciente = await _dbContext.Doctor
                .FirstOrDefaultAsync(m => m.DoctorId == id);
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
            var doctor = await _dbContext.Doctor.FindAsync(id);

            if (doctor == null)
            {
                return NotFound();
            }

            _dbContext.Doctor.Remove(doctor);
            await _dbContext.SaveChangesAsync();
            TempData["Success"] = "Registro eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}
