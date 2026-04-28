using System;
using System.Collections.Generic;

namespace ex7.Models;

public partial class TblStudent
{
    public int StudentId { get; set; }

    public string StudentName { get; set; } = null!;

    public DateOnly DateOfBirth { get; set; }

    public string City { get; set; } = null!;

    public int Age { get; set; }

    public int YearOfEnroll { get; set; }

    public string? Major { get; set; }

    public decimal? Gpa { get; set; }
}
