using System;
using System.Collections.Generic;

namespace MindTechWebAppMvc.Models;

public partial class Assignment
{
    public int AssignmentId { get; set; }

    public string Title { get; set; } = null!;

    public string? Details { get; set; }

    public string CourseNmae { get; set; } = null!;

    public string Instructor { get; set; } = null!;

    public DateTime DueDate { get; set; }
}
