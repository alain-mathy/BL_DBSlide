using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BL_DBSlide.Entities;

public class Student
{
    public int Student_Id { get; set; }

    [StringLength(50)]
    public string? First_Name { get; set; }

    [StringLength(50)]
    public string? Last_Name { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Birth_Date { get; set; }

    [StringLength(50)]
    public string? Login { get; set; }

    public int? Year_Result { get; set; }

    [StringLength(6)]
    public string Course_Id { get; set; } = null!;

    public int? Section_Id { get; set; }

    public Section? Section { get; set; }
}
