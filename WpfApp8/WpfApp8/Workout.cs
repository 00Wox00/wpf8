using System;

namespace WpfApp8
{
    public class Workout
    {
        public DateTime? Date { get; set; }
        public string Type { get; set; } = "";
        public int Minutes { get; set; }
        public string Load { get; set; } = "";
        public string Description { get; set; } = "";

        public string Hours
        {
            get { return (Minutes / 60.0).ToString("0.0") + " ч"; }
        }
    }
}