using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp2.Models;

public partial class Grades
{
    [Key]
    public int grade_id { get; set; }

    public int? student_id { get; set; }

    public int? personnel_id { get; set; }

    [StringLength(80)]
    public string? subject { get; set; }

    [StringLength(5)]
    public string? grade_score { get; set; }

    public DateOnly? date_set { get; set; }

    public int class_id { get; set; }

    public int? grade_numeric { get; set; }

    [ForeignKey("class_id")]
    [InverseProperty("Grades")]
    public virtual Classes _class { get; set; } = null!;

    [ForeignKey("personnel_id")]
    [InverseProperty("Grades")]
    public virtual Personnel? personnel { get; set; }

    [ForeignKey("student_id")]
    [InverseProperty("Grades")]
    public virtual Students? student { get; set; }
}
