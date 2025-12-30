using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp2.Models;

public partial class Departments
{
    [Key]
    public int department_id { get; set; }

    [StringLength(50)]
    public string name { get; set; } = null!;

    [InverseProperty("department")]
    public virtual ICollection<Personnel> Personnel { get; set; } = new List<Personnel>();
}
