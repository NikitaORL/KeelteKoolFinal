using KeelteKool.Models;
using Microsoft.AspNet.Identity;
using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;

namespace KeelteKool.Controllers
{
    [Authorize]
    public class TrainingsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // =========================
        // GET: Trainings — список всех тренингов
        // =========================
        public ActionResult Index()
        {
            var trainings = db.Trainings
                .Include(t => t.Course)
                .Include(t => t.Teacher)
                .ToList();
            return View(trainings);
        }

        // =========================
        // GET: Trainings/Details/5 — детали тренинга + участники
        // =========================
        public ActionResult Details(int id)
        {
            var training = db.Trainings
                .Include(t => t.Course)
                .Include(t => t.Teacher)
                .Include(t => t.Registrations.Select(r => r.ApplicationUser))
                .FirstOrDefault(t => t.Id == id);

            if (training == null) return HttpNotFound();

            return View(training);
        }

        // =========================
        // GET: Trainings/Create — форма добавления
        // =========================
        public ActionResult Create()
        {
            ViewBag.Courses = new SelectList(db.Courses, "Id", "Nimetus");
            ViewBag.Teachers = new SelectList(db.Teachers, "Id", "Nimi");
            return View();
        }

        // =========================
        // POST: Trainings/Create — сохранение нового тренинга
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Training training)
        {
            if (ModelState.IsValid)
            {
                db.Trainings.Add(training);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            // если ошибка — вернуть форму с dropdown
            ViewBag.Courses = new SelectList(db.Courses, "Id", "Nimetus", training.CourseId);
            ViewBag.Teachers = new SelectList(db.Teachers, "Id", "Nimi", training.TeacherId);
            return View(training);
        }

        // =========================
        // POST: Trainings/Delete/5 — удаление без подтверждения
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var training = db.Trainings.Find(id);
            if (training != null)
            {
                db.Trainings.Remove(training);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}