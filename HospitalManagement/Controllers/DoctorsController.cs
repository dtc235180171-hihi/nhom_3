using HospitalManagement.Data;
using HospitalManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Controllers
{
    public class DoctorsController : Controller
    {
        private readonly HospitalContext _db;
        public DoctorsController(HospitalContext db) => _db = db;

        // READ + tìm kiếm theo tên
        public async Task<IActionResult> Index(string? search)
        {
            var query = _db.Doctors.Include(d => d.Patients).AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(d => d.Name.ToLower().Contains(search.ToLower()));
            ViewBag.Search = search;
            return View(await query.ToListAsync());
        }

        public IActionResult Create() => View(new Doctor());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Doctor doctor)
        {
            if (!ModelState.IsValid) return View(doctor);
            _db.Doctors.Add(doctor);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var doctor = await _db.Doctors.FindAsync(id);
            return doctor == null ? NotFound() : View(doctor);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Doctor doctor)
        {
            if (id != doctor.DoctorId) return NotFound();
            if (!ModelState.IsValid) return View(doctor);
            _db.Update(doctor);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var doctor = await _db.Doctors.Include(d => d.Patients).FirstOrDefaultAsync(d => d.DoctorId == id);
            return doctor == null ? NotFound() : View(doctor);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var doctor = await _db.Doctors.Include(d => d.Patients).FirstOrDefaultAsync(d => d.DoctorId == id);
            if (doctor != null)
            {
                _db.Patients.RemoveRange(doctor.Patients);
                _db.Doctors.Remove(doctor);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
