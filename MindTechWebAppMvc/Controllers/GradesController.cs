using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MindTechWebAppMvc.Models;
using MindTechWebAppMvc.ViewModels;


namespace MindTechWebAppMvc.Controllers
{
    public class GradesController : Controller
    {
        private readonly MindTechSiteDbContext _context;

        public GradesController(MindTechSiteDbContext context)
        {
            _context = context;
        }

        public IActionResult List()
        {
            // جلب بيانات الدرجات مع أسماء المواد والطلاب
            var gradeData = _context.Grades
                .Include(g => g.Course)
                .Include(g => g.Student)
                .ToList()
                .GroupBy(g => g.Student)
                .ToList();
            return View(gradeData);
        }



        public IActionResult Edit(int id)
        {
            // جلب جميع الدرجات الخاصة بالطالب مع بيانات المواد
            var studentGrades = _context.Grades
                .Include(g => g.Course)
                .Include(g => g.Student)
                .Where(g => g.StudentId == id)
                .ToList();

            if (!studentGrades.Any())
            {
                return NotFound("No grades found for the student.");
            }

            // إرسال بيانات الدرجات مع الطالب إلى العرض
            return View(studentGrades);
        }




        [HttpPost]
        public IActionResult Edit(List<Grade> grades)
        {
            if (grades != null && grades.Count > 0)
            {
                foreach (var grade in grades)
                {
                    // جلب السجل من قاعدة البيانات بناءً على الـ GradeId
                    var existingGrade = _context.Grades.FirstOrDefault(g => g.GradeId == grade.GradeId);
                    if (existingGrade != null)
                    {
                        existingGrade.Grade1 = grade.Grade1; // تحديث الدرجة
                        _context.Entry(existingGrade).State = EntityState.Modified; // تحديد حالة التحديث
                    }
                }

                // حفظ التغييرات في قاعدة البيانات
                _context.SaveChanges();

                // إعادة توجيه المستخدم إلى صفحة التأكيد
                return RedirectToAction("List", new { id = grades.FirstOrDefault()?.StudentId });
            }

            return BadRequest("Invalid grade data provided.");
        }





        [HttpPost]
        public IActionResult DeleteAll(int studentId)
        {
            try
            {
                // البحث عن جميع الدرجات الخاصة بالطالب
                var grades = _context.Grades.Where(g => g.StudentId == studentId).ToList();

                if (!grades.Any())
                {
                    return NotFound("No grades found for the student.");
                }

                // حذف السجلات
                _context.Grades.RemoveRange(grades);

                // حفظ التغييرات
                _context.SaveChanges();

                // إعادة التوجيه بعد الحذف
                return RedirectToAction("List");
            }
            catch (Exception ex)
            {
                // التعامل مع الأخطاء
                return BadRequest($"An error occurred: {ex.Message}");
            }
        }

        // GET: Grades/Create?studentId=5
        public IActionResult Create(int? studentId)
        {
            if (!studentId.HasValue)
            {
                // في حال عدم اختيار طالب، نقوم بإنشاء قائمة اختيار باستخدام اسم الطالب الكامل الذي يتم تجميعه
                ViewBag.StudentId = new SelectList(
                    _context.Students.Select(s => new
                    {
                        s.StudentId,
                        FullName = ((s.FirstName ?? "") + " " + (s.MiddleName ?? "") + " " + (s.LastName ?? "")).Trim()
                    }).ToList(),
                    "StudentId",
                    "FullName"
                );
                // يتم إرسال نموذج فارغ بحيث يتم عرض قائمة اختيار الطالب في الفيو
                return View(new List<StudentGradeViewModel>());
            }

            // جلب الطالب المحدد من قاعدة البيانات
            var student = _context.Students.Find(studentId.Value);
            if (student == null)
            {
                return NotFound("الطالب غير موجود.");
            }

            // جلب قائمة المواد
            var courses = _context.Courses.ToList();

            // إنشاء قائمة viewmodel تربط بين الطالب والمواد مع تعيين قيمة افتراضية للدرجة (0)
            var viewModel = courses.Select(c => new StudentGradeViewModel
            {
                StudentId = student.StudentId,
                CourseId = c.CourseId,
                CourseName = c.CourseName,
                GradeValue = 0m
            }).ToList();

            return View(viewModel);
        }

        // POST: Grades/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(List<StudentGradeViewModel> model)
        {
            if (model == null || !model.Any())
            {
                ModelState.AddModelError(string.Empty, "لم يتم إرسال بيانات.");
                return View(model);
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // تحويل كل عنصر من ViewModel إلى كيان Grade وحفظه في قاعدة البيانات
                    foreach (var item in model)
                    {
                        var grade = new Grade
                        {
                            StudentId = item.StudentId,
                            CourseId = item.CourseId,
                            Grade1 = item.GradeValue
                        };

                        _context.Grades.Add(grade);
                    }

                    _context.SaveChanges();
                    return RedirectToAction("List");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, "حدث خطأ أثناء حفظ البيانات: " + ex.Message);
                }
            }
            return View(model);
        }

        // باقي الأكشنات مثل List, Edit, DeleteAll تكون على ما سبق تقديمه.
        // ...
    }
}