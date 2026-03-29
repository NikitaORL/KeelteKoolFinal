using KeelteKool.Models;
using System.Linq;
using System.Web.Mvc;

namespace KeelteKool.Controllers
{
    public class TeachersController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // =========================
        // INDEX (список)
        // =========================
        public ActionResult Index()
        {
            var teachers = db.Teachers.ToList();
            return View(teachers);
        }

        // =========================
        // CREATE (GET)
        // =========================
        public ActionResult Create()
        {
            ViewBag.Users = new SelectList(db.Users.ToList(), "Id", "Email");
            return View();
        }

        // =========================
        // CREATE (POST)
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Teacher teacher)
        {
            if (ModelState.IsValid)
            {
                db.Teachers.Add(teacher);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Users = new SelectList(db.Users.ToList(), "Id", "Email", teacher.ApplicationUserId);
            return View(teacher);
        }

        // =========================
        // DELETE
        // =========================
        public ActionResult Delete(int id)
        {
            var teacher = db.Teachers.Find(id);
            if (teacher != null)
            {
                db.Teachers.Remove(teacher);
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}