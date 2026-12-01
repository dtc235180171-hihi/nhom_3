using HospitalManagement.Data;
using HospitalManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Controllers
{
    public class PatientsController : Controller
    {
        private readonly HospitalContext _db;
        public PatientsController(HospitalContext db) => _db = db;

        // READ + tìm kiếm theo tên, hiển thị qua ViewModel (kết hợp Doctor + Patient)
        public async Task<IActionResult> Index(string? search)
        {
            var query = _db.Patients.Include(p => p.Doctor).AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(p => p.Name.ToLower().Contains(search.ToLower()));

            var list = await query.Select(p => new PatientDoctorViewModel
            {
                PatientId = p.PatientId,
                PatientName = p.Name,
                Phone = p.Phone,
                Address = p.Address,
                DoctorName = p.Doctor!.Name,
                Specialty = p.Doctor!.Specialty
            }).ToListAsync();

            ViewBag.Search = search;
            return View(list);
        }

        public IActionResult Create()
        {
            LoadDoctors();
            return View(new Patient());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Patient patient)
        {
            if (!ModelState.IsValid) { LoadDoctors(patient.DoctorId); return View(patient); }
            _db.Patients.Add(patient);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var patient = await _db.Patients.FindAsync(id);
            if (patient == null) return NotFound();
            LoadDoctors(patient.DoctorId);
            return View(patient);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Patient patient)
        {
            if (id != patient.PatientId) return NotFound();
            if (!ModelState.IsValid) { LoadDoctors(patient.DoctorId); return View(patient); }
            _db.Update(patient);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var patient = await _db.Patients.Include(p => p.Doctor).FirstOrDefaultAsync(p => p.PatientId == id);
            return patient == null ? NotFound() : View(patient);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var patient = await _db.Patients.FindAsync(id);
            if (patient != null)
            {
                _db.Patients.Remove(patient);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private void LoadDoctors(int? selected = null)
        {
            ViewBag.DoctorId = new SelectList(_db.Doctors.ToList(), "DoctorId", "Name", selected);
        }
    }
}
