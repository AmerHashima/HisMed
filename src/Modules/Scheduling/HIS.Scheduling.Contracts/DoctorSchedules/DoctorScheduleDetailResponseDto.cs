namespace HIS.Scheduling.Contracts.DoctorSchedules
{
    public class DoctorScheduleDetailResponseDto
    {
        public Guid Oid { get; set; }
        public Guid DayOfWeekId { get; set; }
        public string DayOfWeekNameEn { get; set; }
        public string DayOfWeekNameAr { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public float SlotDurationMinutes { get; set; }
    }
}
