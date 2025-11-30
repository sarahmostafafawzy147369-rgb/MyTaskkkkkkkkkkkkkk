using Microsoft.AspNetCore.Mvc.Rendering;

namespace MyTasks.ViewModels
{
    public class StudentCreateViewModel
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string URL { get; set; }
        public List<int> SelectedCourseIds { get; set; }
        public List<SelectListItem> AllCourses { get; set; }
    }
}
