using WebApplication3.Models;

namespace MyTasks.Models
{
    public class StudentCourse
    {
        public int Studentid { get; set; }  
        public Student Student { get; set; }    
        public int Courseid { get; set; }   
        public Course Course { get; set; }
    }
}
