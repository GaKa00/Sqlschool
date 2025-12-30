using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp2.Models;

[Index("personalnumber", Name = "UQ__Students__BC231D93B8E5101A", IsUnique = true)]
public partial class Students
{
    [Key]
    public int student_id { get; set; }

    [StringLength(80)]
    public string? fullname { get; set; }

    [StringLength(20)]
    public string? personalnumber { get; set; }

    [InverseProperty("student")]
    public virtual ICollection<Grades> Grades { get; set; } = new List<Grades>();

    [ForeignKey("student_id")]
    [InverseProperty("student")]
    public virtual ICollection<Classes> _class { get; set; } = new List<Classes>();
}


