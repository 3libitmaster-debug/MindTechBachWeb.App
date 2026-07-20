using System;
using System.Collections.Generic;

namespace MindTechWebAppMvc.Models;

public partial class Grade
{
    public int GradeId { get; set; }

    public int StudentId { get; set; }

    public string CourseId { get; set; } = null!;

    public decimal Grade1 { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;
}
