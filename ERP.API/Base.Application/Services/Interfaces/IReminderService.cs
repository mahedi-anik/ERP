using Base.Domain.Entities.Notification;

namespace Base.Application.Services.Interfaces;

public interface IReminderService
{
    public Task<List<NotificationSetupActionModel>> GetCurrentReminders();

    public Task<bool> IsReminderApplicable(ReminderEntityModel model);
}
