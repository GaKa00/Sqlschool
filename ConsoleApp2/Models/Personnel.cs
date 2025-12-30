using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp2.Models;

public partial class Personnel
{
    [Key]
    public int personnel_id { get; set; }

    public int? class_id { get; set; }

    [StringLength(50)]
    public string? fullname { get; set; }

    [StringLength(20)]
    public string? title { get; set; }

    public int? department_id { get; set; }

    public DateOnly? start_date { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? salary { get; set; }

    [InverseProperty("personnel")]
    public virtual ICollection<Grades> Grades { get; set; } = new List<Grades>();

    [ForeignKey("class_id")]
    [InverseProperty("Personnel")]
    public virtual Classes? _class { get; set; }

    [ForeignKey("department_id")]
    [InverseProperty("Personnel")]
    public virtual Departments? department { get; set; }
}
