using System;
namespace iD
{
    // --- ИЗМЕНЕНО: Добавлено поле OperatorName ---
    public class MbkRecord
    {
        public int ID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime StopDate { get; set; }
        public string Label { get; set; }
    }
}