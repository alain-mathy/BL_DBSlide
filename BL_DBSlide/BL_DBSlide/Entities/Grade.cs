using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BL_DBSlide.Entities;

public class Grade
{
    [Key]
    [Column("Grade")]
    [StringLength(2)]
     
    public string Grade1 { get; set; } = null!;

    public int Lower_bound { get; set; }

    public int Upper_bound { get; set; }
}
