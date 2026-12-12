using System;
using System.Collections.Generic;
using System.Text;

namespace BL_DBSlide.Shared.DTOs
{
    public class SectionSummaryDto
    {
        public int SectionId { get; set; }
        public string SectionName { get; set; } = string.Empty;
        public int StudentCount { get; set; }
        public double AverageResult { get; set; }
        public string DelegateName { get; set; } = "Non assigné";
    }
}
