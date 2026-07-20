using System;
using System.Collections.Generic;

namespace MindTechWebAppMvc.Models;

public partial class Student
{
    public int StudentId { get; set; }

    public string FirstName { get; set; } = null!;

    public string? MiddleName { get; set; }

    public string LastName { get; set; } = null!;

    public DateOnly DateOfBirth { get; set; }

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public DateTime? RegistrationDate { get; set; }

    public string Role { get; set; } = "User";

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
}
