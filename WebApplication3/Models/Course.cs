using System.ComponentModel.DataAnnotations;

namespace MyTasks.Models
{
    public class Course
    {
        [Key]  
        public int id { get; set; } 
        public string title { get; set; }
        public ICollection<StudentCourse> StudentCourses { get; set; }
    }
}
