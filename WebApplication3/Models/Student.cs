using MyTasks.Models;
using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Models
{
    public class Student
    {
        [Key] 
        public int id { get; set; } 
        public string Name { get; set; }    
        public string Email { get; set; }   
        public string URL { get; set; } 
        public ICollection<StudentCourse> StudentCourses { get; set; }  

    }
}
