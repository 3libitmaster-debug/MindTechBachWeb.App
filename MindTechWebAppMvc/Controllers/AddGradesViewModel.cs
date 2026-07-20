using Microsoft.AspNetCore.Mvc.Rendering;

namespace MindTechWebAppMvc.Controllers
{
    internal class AddGradesViewModel
    {
        public List<SelectListItem> Students { get; set; }
        public object Courses { get; set; }
        public int SelectedStudentId { get; internal set; }
    }
}