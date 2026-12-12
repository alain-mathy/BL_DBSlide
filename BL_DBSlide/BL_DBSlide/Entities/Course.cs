using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BL_DBSlide.Entities;

public class Course
{
    [StringLength(8)]
    public string Course_id { get; set; } = null!;

    [StringLength(200)]
    public string Course_name { get; set; } = null!;

    [Column(TypeName = "decimal(3, 1)")]
    public decimal Course_ects { get; set; }

    public int Professor_Id { get; set; }

    public Professor Professor { get; set; } = null!;
}
