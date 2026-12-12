using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BL_DBSlide.Entities;

public class Professor
{
    public int Professor_id { get; set; }

    [StringLength(30)]
    public string Professor_name { get; set; } = null!;

    [StringLength(30)]
    public string Professor_surname { get; set; } = null!;

    public int Professor_office { get; set; }

    [StringLength(30)]
    public string Professor_email { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime Professor_hire_date { get; set; }

    public int Professor_wage { get; set; }

    public ICollection<Course> Courses { get; set; } = new List<Course>();
    public int Section_Id { get; set; }

    public Section Section { get; set; } = null!;
}
