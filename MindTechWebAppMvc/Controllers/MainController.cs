using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MindTechWebAppMvc.Models;
using MindTechWebAppMvc.ViewModels;

namespace MindTechWebAppMvc.Controllers
{
    public class MainController : Controller
    {
        private readonly MindTechSiteDbContext _context;

        public MainController(MindTechSiteDbContext context)
        {
            _context = context;
        }

        public IActionResult Home()
        {
            // التحقق من وجود البريد الإلكتروني في الجلسة
            if (HttpContext.Session.GetString("UserEmail") == null)
            {
                return RedirectToAction("Login");
            }

            ViewBag.UserEmail = HttpContext.Session.GetString("UserEmail");

            var events = _context.Events.ToList();
            return View(events);
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var student = _context.Students.FirstOrDefault(s => s.Email == email && s.Password == password);

            if (student != null)
            {
                // تخزين بيانات الطالب في الجلسة
                HttpContext.Session.SetString("UserEmail", student.Email);
                HttpContext.Session.SetString("Role", student.Role);
                return RedirectToAction("Home");
            }
            else
            {
                ViewBag.Message = "Invalid Email or Password!";
                return View();
            }
        }



        public IActionResult Profile()
        {
            // التحقق من البريد الإلكتروني في الجلسة
            if (HttpContext.Session.GetString("UserEmail") == null)
            {
                return RedirectToAction("Login");
            }

            string email = HttpContext.Session.GetString("UserEmail");

            // البحث عن بيانات الطالب
            var student = _context.Students.FirstOrDefault(s => s.Email == email);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }



        public IActionResult Grades()
        {
            // التحقق من تسجيل الدخول
            if (HttpContext.Session.GetString("UserEmail") == null)
            {
                return RedirectToAction("Login");
            }

            // جلب البريد الإلكتروني من الجلسة
            string email = HttpContext.Session.GetString("UserEmail");

            // العثور على الطالب بناءً على البريد الإلكتروني
            var student = _context.Students.FirstOrDefault(s => s.Email == email);

            if (student == null)
            {
                return NotFound();
            }

            // جلب قائمة المواد والدرجات وتحويلها إلى ViewModel
            var grades = _context.Grades
                .Where(g => g.StudentId == student.StudentId)
                .Include(g => g.Course) // تضمين بيانات المادة
                .Select(g => new StudentGradeViewModel
                {
                    CourseName = g.Course.CourseName,
                    GradeValue = g.Grade1
                })
                .ToList();

            ViewBag.StudentName = $"{student.FirstName} {student.LastName}"; // اسم الطالب
            return View(grades); // تمرير البيانات إلى الفيو
        }

        public ActionResult Assignment()
        {
            var Ass = _context.Assignments.ToList();
            return View(Ass);
        }

        public ActionResult AboutUs() 
        {
            return View();
        
        }




    }
}
