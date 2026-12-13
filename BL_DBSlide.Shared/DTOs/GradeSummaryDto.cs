using System;
using System.Collections.Generic;
using System.Text;

namespace BL_DBSlide.Shared.DTOs
{
    public class GradeSummaryDto
    {
        public string Grade { get; set; } = string.Empty;
        public int LowerBound { get; set; }
        public int UpperBound { get; set; }
        public int StudentCount { get; set; }
        public double Percentage { get; set; }
        public List<string> StudentNames { get; set; } = [];
    }
}
