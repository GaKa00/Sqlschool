using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp2.Models;

public partial class Classes
{
    [Key]
    public int class_id { get; set; }

    [StringLength(30)]
    public string? class_name { get; set; }

    [StringLength(5)]
    public string? class_code { get; set; }

    public bool is_Active { get; set; }

    [InverseProperty("_class")]
    public virtual ICollection<Grades> Grades { get; set; } = new List<Grades>();

    [InverseProperty("_class")]
    public virtual ICollection<Personnel> Personnel { get; set; } = new List<Personnel>();

    [ForeignKey("class_id")]
    [InverseProperty("_class")]
    public virtual ICollection<Students> student { get; set; } = new List<Students>();
}
