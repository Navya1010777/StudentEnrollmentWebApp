using Microsoft.AspNetCore.Mvc;
using WebApStudentEnrolment.Models;
using WebApStudentEnrolment.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApStudentEnrolment.Controllers
{
    public class EnrollmentController : Controller
    {
        private readonly IEnrolments _enrollmentRepo;
        private readonly IStudent _studentRepo;
        private readonly ICourse _courseRepo;
        //public EnrollmentController(IEnrolments enrolments)
        //{
        //    _enrollmentRepo = enrolments;
        //}

        public EnrollmentController(IEnrolments enrolments, IStudent students, ICourse courses)
        {
            _enrollmentRepo = enrolments;
            _studentRepo = students;
            _courseRepo = courses;
        }


        // GET: Enrollments
        public async Task<IActionResult> Index()
        {
            var enrollments = await _enrollmentRepo.GetAllEnrolments();
            return View(enrollments);
        }

        // GET: Enrollments/Details/5

        public async Task<IActionResult> Details(int id)
        {
            var enrollment = await _enrollmentRepo.GetEnrolmentById(id);
            if (enrollment == null)
            {
                return NotFound();
            }
            return View(enrollment);
        }

        // GET: Enrollments/Create
        //Task<ViewResult>
        public async Task<ViewResult> Create()
        {
            try
            {
                var students = await _studentRepo.GetAllStudents();
                ViewBag.StudentId = students.Any()
                    ? new SelectList(students, "Id", "Name")
                    : new SelectList(new List<SelectListItem>());


                var courses = await _courseRepo.GetAllCourses();
                ViewBag.CourseId = courses.Any()
                    ? new SelectList(courses, "Id", "Name")
                    : new SelectList(new List<SelectListItem>());
                
                //ViewData["StudentId"] = new SelectList(students, "StudentId", "Name");
                //ViewData["CourseId"] = new SelectList(courses, "CourseId", "Name");

            }
            catch (Exception ex)
            {
                // Log the exception (ex) here
                ModelState.AddModelError(string.Empty, "An error occurred while loading data.");
            }
            //ViewData["Title"] = "Courses";
            return View();
        }

        // POST: Enrollments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,StudentId,CourseId,EnrolmentDate")] Enrolment enrolment)
        {
            var students = await _studentRepo.GetAllStudents();
            var courses = await _courseRepo.GetAllCourses();
            if (ModelState.IsValid)
            {
                await _enrollmentRepo.AddEnrolment(enrolment);
                return RedirectToAction(nameof(Index));
            }
            ViewData["StudentId"] = new SelectList(students, "Id", "Name");
            ViewData["CourseId"] = new SelectList(courses, "Id", "Name");
            return View(enrolment);
        }

        // GET: Enrollments/Edit/5

        public async Task<IActionResult> Edit(int id)
        {
            var enrollment = await _enrollmentRepo.GetEnrolmentById(id);
            if (enrollment == null)
            {
                return NotFound();
            }
            return View(enrollment);

        }

        // POST: Enrollments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id", "StudentId", "CourseId", "EnrolmentDate")] Enrolment enrolment)
        {
            if (id != enrolment.Id)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                await _enrollmentRepo.UpdateEnrolment(id, enrolment);
                return RedirectToAction(nameof(Index));
            }
            return View(enrolment);
        }

        // GET: Enrollments/Delete/5

        public async Task<IActionResult> Delete(int id)
        {
            var enrollment = await _enrollmentRepo.GetEnrolmentById(id);
            if (enrollment == null)
            {
                return NotFound();
            }
            return View(enrollment);
        }

        // POST: Enrollments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var enrollment = await _enrollmentRepo.GetEnrolmentById(id);
            if (enrollment != null)
            {
                await _enrollmentRepo.DeleteEnrolment(id);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
