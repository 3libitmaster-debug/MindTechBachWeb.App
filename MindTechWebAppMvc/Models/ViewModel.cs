namespace MindTechWebAppMvc.ViewModels
{
    public class StudentGradeViewModel
    {
        public int StudentId { get; set; }
        public string CourseId { get; set; } = null!;
        public string CourseName { get; set; } = null!;
        public decimal GradeValue { get; set; }
    }

}
