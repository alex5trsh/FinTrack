
namespace FinTrackLibrary.DTO
{
    public class ReminderPullDTO
    {
        public List<ReminderDTO> UpdatedReminders { get; set; }

        public List<int> DeletedReminderIds { get; set; }
    }
}
