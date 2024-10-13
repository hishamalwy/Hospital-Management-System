using Hospital_Management_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hospital_Management_System.Controllers
{
    public class PatientController : Controller
    {
        private readonly HmsContext _context;

        public PatientController(HmsContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Dashboard()
        {
            var patients = await _context.Patients.ToListAsync();
            return View(patients);
        }
        public async Task<IActionResult> Profile(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patient = await _context.Patients
                .Include(p => p.PatientNavigation)
                .FirstOrDefaultAsync(m => m.PatientId == id);

            if (patient == null)
            {
                return NotFound();
            }

            return View(patient);
        }
        public async Task<IActionResult> Edit(int id)
        {
            var patient = await _context.Patients
                .Include(p => p.PatientNavigation)
                .FirstOrDefaultAsync(p => p.PatientId == id);

            if (patient == null)
            {
                return NotFound();
            }

            return View(patient);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Patient patient)
        {
            if (id != patient.PatientId)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(patient);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Patients.Any(e => e.PatientId == id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                return RedirectToAction(nameof(Profile), new { id = patient.PatientId });
            }

            return View(patient);
        }
    }

    //public async Task<IActionResult> Listofpatients()
    //{
    //    return View(await _context.Patients.ToListAsync());

    //}
    //public IActionResult UpdateProfile(int id)
    //{
    //    var patient = _context.Patients.Include(p => p.PatientNavigation) // Include related user data
    //                              .FirstOrDefault(p => p.PatientId == id); // Replace ApplicationUserId with PatientId or another field
    //    if (patient == null)
    //    {
    //        return NotFound(); // Handle if patient is not found
    //    }
    //    return View(patient);
    //}
    //[HttpPost]
    //[ValidateAntiForgeryToken]
    //public ActionResult UpdateProfile(int id, Patient model)
    //{
    //    var patient = _context.Patients.Include(p => p.PatientNavigation) // Include related user data
    //                    .FirstOrDefault(p => p.PatientId == id);
    //    patient.MedicalHistory = model.MedicalHistory;
    //    patient.Allergies = model.Allergies;
    //    patient.CurrentMedications = model.CurrentMedications;
    //    patient.EmergencyContact = model.EmergencyContact;

    //    _context.SaveChanges();
    //    return RedirectToAction("Details", new { id = patient.PatientId });
    //    //return View();
    //}



    //// GET: /Patient/Details/{id}
    //public IActionResult Details(int id)
    //{
    //    var patient = _context.Patients.Include(p => p.PatientNavigation) // Include related user data
    //                    .FirstOrDefault(p => p.PatientId == id);
    //    if (patient == null)
    //    {
    //        return NotFound();
    //    }
    //    return View(patient);
    //}


    //public IActionResult ListOfAppointments()
    //{
    //    // Get the list of active appointments along with the associated patient information
    //    var appointments = _context.Appointments
    //        .Include(c => c.Patient) // Include the Patient data
    //        .Where(c => c.Status == "Active") // Filter for active appointments
    //        .ToList(); // Execute the query and convert to a list

    //    // Pass the appointments to the view
    //    return View(appointments);
    //}

    //public IActionResult ListOfDoctors()
    //{
    //    var doctors = _context.Doctors.Include(d => d.Department).ToList();
    //    return View(doctors);
    //}
    //public IActionResult DoctorDetail(int id)
    //{
    //    var doctor = _context.Doctors.Include(d => d.Appointments)
    //                                .FirstOrDefault(d => d.DoctorId == id);
    //    if (doctor == null)
    //    {
    //        return NotFound();
    //    }
    //    return View(doctor);
    //}

    //// GET: /Patient/Search
    //public IActionResult Search()
    //{
    //    return View();
    //}

    //// POST: /Patient/Search
    //[HttpPost]
    //[ValidateAntiForgeryToken]
    //public IActionResult Search(int id)
    //{
    //    var patient = _context.Patients.Include(p => p.PatientNavigation)
    //                        .FirstOrDefault(p => p.PatientId == id);
    //    if (patient == null)
    //    {
    //        return NotFound(); // Handle if patient is not found
    //    }

    //    return RedirectToAction("UpdateProfile", new { id = patient.PatientId }); // Redirect to UpdateProfile
    //}
    //// GET: /Patient/AppointmentHistory/{id}
    //public IActionResult AppointmentHistory(int id)
    //{
    //    var appointments = _context.Appointments.Where(a => a.PatientId == id && a.Status == "Completed").ToList();

    //    if (!appointments.Any())
    //    {
    //        TempData["Message"] = "No past appointments found.";
    //    }

    //    return View(appointments);
    //}

}