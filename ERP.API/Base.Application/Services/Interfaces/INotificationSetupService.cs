using Base.Domain.Entities.Notification;
using Base.Domain.Entities.System;
using Base.Domain.Enums;

namespace Base.Application.Services.Interfaces;

public interface INotificationSetupService // : IBaseService<NotificationSetup>
{
    public Task<List<NotificationSetupActionModel>> GetNotificationSetupActionsByModuleActionAsync(
        string moduleId,
        int actionId,
        NotificationSetupType type,
        ActionGroupFilterModel filter,
        params dynamic[] variables
    );

    public Task<NotificationSetupActionModel> ProcessNotificationSetupAction(
        NotificationSetupAction action,
        ActionGroupFilterModel filter,
        dynamic[] variables
    );

    public string GetFormattedString(string format, params dynamic[] variables);
}
