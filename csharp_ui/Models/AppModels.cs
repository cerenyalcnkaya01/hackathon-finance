using System;
using System.Collections.Generic;

namespace csharp_ui.Models
{
    public class Indicator
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsSelected { get; set; }
    }

    public class UserProfile
    {
        public string Name { get; set; } = string.Empty;
        public bool IsDefault { get; set; }
        public List<Indicator> SelectedIndicators { get; set; } = new();
    }

    public class StockData
    {
        public string Symbol { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public double Open { get; set; }
        public double High { get; set; }
        public double Low { get; set; }
        public double Close { get; set; }
        public long Volume { get; set; }
    }

    public class AnalysisResult
    {
        public string Symbol { get; set; } = string.Empty;
        public string Signal { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public double Confidence { get; set; }
    }
}
