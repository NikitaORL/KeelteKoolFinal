using System.Linq;
using System.Web.Mvc;
using KeelteKool.Models;
using Microsoft.AspNet.Identity;
using System.Data.Entity;

public class CoursesController : Controller
{
    private ApplicationDbContext db = new ApplicationDbContext();



    [Authorize] // любой залогиненный пользователь
    public ActionResult AllCourses()
    {
        var trainings = db.Trainings
            .Include(t => t.Course)
            .Include(t => t.Teacher)
            .ToList();

        return View(trainings);
    }





    [Authorize(Roles = "Admin")]
    public ActionResult Index()
    {
        var courses = db.Courses.ToList();
        return View(courses);
    }


    [Authorize(Roles = "Admin")]
    public ActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public ActionResult Create(Course course)
    {
        if (ModelState.IsValid)
        {
            db.Courses.Add(course);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        return View(course);
    }

 
    [Authorize(Roles = "Admin")]
    public ActionResult Edit(int id)
    {
        var course = db.Courses.Find(id);
        return View(course);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public ActionResult Edit(Course course)
    {
        if (ModelState.IsValid)
        {
            db.Entry(course).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        return View(course);
    }


    [Authorize(Roles = "Admin")]
    public ActionResult Delete(int id)
    {
        var course = db.Courses.Find(id);
        return View(course);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public ActionResult DeleteConfirmed(int id)
    {
        var course = db.Courses.Find(id);

        db.Courses.Remove(course);
        db.SaveChanges();

        return RedirectToAction("Index");
    }

 
    // ÕPILANE 
    [Authorize(Roles = "Opilane")]
    public ActionResult MyCourses()
    {
        string userId = User.Identity.GetUserId();

        var myRegistrations = db.Registrations
            .Where(r => r.ApplicationUserId == userId && r.Staatus == "Kinnitatud")
            .Select(r => r.Training)
            .Include(t => t.Course)
            .Include(t => t.Teacher)
            .ToList();

        return View(myRegistrations);
    }
}