using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BL_DBSlide.Entities;

public class Section
{
    public int Section_Id { get; set; }

    [StringLength(50)]
    public string? Section_Name { get; set; }

    public int? Delegate_Id { get; set; }

    public ICollection<Professor> Professors { get; set; } = new List<Professor>();

    public ICollection<Student> Students { get; set; } = new List<Student>();
}
