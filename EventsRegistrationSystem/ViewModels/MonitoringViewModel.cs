namespace EventsRegistrationSystem.ViewModels
{
    public class MonitoringViewModel
    {
        public string? EventName { get; set; }
        public List<MonitoringRecordViewModel> Records { get; set; } = [];
        public int RecordCount { get; set; }
        public decimal TotalFeesPaid { get; set; }
        public decimal TotalDiscounts { get; set; }
    }

    public class MonitoringRecordViewModel
    {
        public string EventName { get; set; } = string.Empty;
        public string ParticipantName { get; set; } = string.Empty;
        public DateOnly RegistrationDate { get; set; }
        public decimal FeePaid { get; set; }
    }
}
