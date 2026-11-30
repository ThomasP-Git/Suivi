using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Suivi.Models
{
    public class Habit
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public List<DateTime> DoneDates { get; set; } = new();

        public bool IsDoneToday() => DoneDates.Any(d => d.Date == DateTime.Today);

        public int CurrentStreak()
        {
            int streak = 0;
            DateTime day = DateTime.Today;
            while (DoneDates.Any( d => d.Date == day))
            {
                streak++;
                day = day.AddDays(-1);
            }
            return streak;
        }

    }
}
