using System;
using System.Collections.Generic;

namespace ex7.Models;

public partial class TblCourse
{
    public int CourseId { get; set; }

    public string CourseName { get; set; } = null!;

    public int Credits { get; set; }

    public int DepartmentId { get; set; }

    public int InstructorId { get; set; }
}
