using BirthdayNotifications.Data.Models.Constants;

namespace BirthdayNotifications.Data.Models.Fsm;

public class UserState
{
    public int? TargetPersonId { get; set; }

    public string? TempName { get; set; }

    public DateOnly? TempBirthDate { get; set; }

    public UserStep Step { get; set; } = UserStep.None;
}
