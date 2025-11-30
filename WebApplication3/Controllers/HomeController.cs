using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyTasks.Data;
using MyTasks.Models;
using MyTasks.ViewModels;
using System.Diagnostics;
using System.IO;
using WebApplication3.Models;

namespace WebApplication3.Controllers
{
    public class HomeController : Controller
    {
        private readonly MyDbcontext _myDbcontext;
        public HomeController(MyDbcontext myDbcontext)
        {
            _myDbcontext= myDbcontext;
        }
        [HttpGet]
        public IActionResult create()
        {
            var studen = new StudentCreateViewModel
            {
                AllCourses=_myDbcontext.Courses.Select(c => new SelectListItem
                {
                    Text=c.title,
                    Value=c.id.ToString()
                }).ToList(),
                SelectedCourseIds = new List<int>()
            };
            return View(studen);
        }

        [HttpPost]
        public async Task<IActionResult> create(StudentCreateViewModel model, IFormFile Stdimg)
        {
            var student = new Student
            {
                Name = model.Name,
                Email = model.Email,
                URL = ""
            };

            _myDbcontext.Students.Add(student);
            await _myDbcontext.SaveChangesAsync();

            foreach (var Selectedcours in model.SelectedCourseIds)
            {
                _myDbcontext.StudentCourses.Add(new StudentCourse
                {
                    Courseid = Selectedcours,
                    Studentid = student.id
                });
            }

            await _myDbcontext.SaveChangesAsync();

            var ExtStdImg = Path.GetExtension(Stdimg.FileName);
        //    var ExtStdImg = Path.GetExtension(Stdimg.FileName);
            var imagePath = $"wwwroot/Images/{student.id}{ExtStdImg}";

            using (var stream = new FileStream(imagePath, FileMode.Create))
            {
                await Stdimg.CopyToAsync(stream);
            }

            student.URL = $"/Images/{student.id}{ExtStdImg}";
            await _myDbcontext.SaveChangesAsync();

            return RedirectToAction("Index");
        }
        public IActionResult Index()
        {
            var students = _myDbcontext.Students.ToList();
            return View(students);
        }
        public IActionResult Delete( int id)
        {
            var student = _myDbcontext.Students
                .Include(cs => cs.StudentCourses)
                .ThenInclude(sc => sc.Course);
            _myDbcontext.StudentCourses.RemoveRange(student.StudentCourses);
            if (!string.IsNullOrEmpty(student.URL))
            {
                var imagePath = Path.Combine("wwwroot", student.URL.TrimStart('/'));
                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }
            _myDbcontext.Students.Remove(student);
            await _myDbcontext.SaveChangesAsync();

            return RedirectToAction("Index");   
        }

    }
}
    
