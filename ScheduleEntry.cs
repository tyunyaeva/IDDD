using System;
using Newtonsoft.Json;

namespace Statistic
{
    // Модель для записи в schedule_assignments.json
    public class ScheduleAssignment
    {
        public int OperatorId { get; set; }

        [JsonProperty("Date")]
        public DateTime Date { get; set; } // В формате "2025-09-16T00:00:00"

        [JsonProperty("WorkStart")]
        public string WorkStart { get; set; } // "HH:mm:ss"

        [JsonProperty("WorkEnd")]
        public string WorkEnd { get; set; }

        [JsonProperty("LunchStart")]
        public string LunchStart { get; set; } // Может быть null/пустым

        [JsonProperty("LunchEnd")]
        public string LunchEnd { get; set; }

        [JsonProperty("Timestamp")] // Для разрешения конфликтов при загрузке
        public DateTime Timestamp { get; set; }
    }
}
