using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.Notification;
using Base.Domain.Entities.System;
using Base.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Base.Application.Services;

public class ReminderService(
    IGenericRepository genericRepository,
    INotificationSetupService notificationSetupService
) : IReminderService
{
    public async Task<List<NotificationSetupActionModel>> GetCurrentReminders()
    {
        List<NotificationSetupActionModel> result = [];

        var dbSet = genericRepository.GetAsQueryable<Reminder>();

        var reminders = await dbSet
            .Where(f => !f.IsCompleted)
            .Include(i => i.SetupAction)
            .ThenInclude(i => i.Setup)
            .ToListAsync();

        if (reminders.Count > 0)
        {
            var validReminders = reminders.Where(w => IsReminderSettingsValid(w)).ToList();

            if (validReminders.Count > 0)
            {
                dynamic entities = null;
                var moduleWiseReminders = reminders.GroupBy(g => g.SetupAction.Setup.For).ToList();

                foreach (var moduleWiseReminder in moduleWiseReminders)
                {
                    var entityIds = moduleWiseReminder.Select(s => s.SourceId).ToList();

                    switch (moduleWiseReminder.Key) {
                        //case ModuleTypeEnum.SalesDeliveryChallan:
                        //    {
                        //        entities = await _context
                        //            .DeliveryOrders.Include(i => i.DeliveryItems)
                        //            .Where(w => entityIds.Contains(w.Id))
                        //            .ToListAsync();
                        //        try
                        //        {
                        //            var actionEntities = reminders
                        //                .Select(s =>
                        //                {
                        //                    var entity = (
                        //                        (List<DeliveryOrder>)entities
                        //                    ).FirstOrDefault(x => x.Id == s.SourceId);
                        //                    var model = new ReminderEntityModel
                        //                    {
                        //                        Reminder = s,
                        //                        Params = new dynamic[] { entity },
                        //                        Filter = new ActionGroupFilterModel()
                        //                        {
                        //                            DistributorId = entity.DistributorId.Value,
                        //                        },
                        //                    };
                        //                    return model;
                        //                })
                        //                .Where(w => IsReminderApplicable(w).Result)
                        //                .Select(s => new NotificationActionEntityModel()
                        //                {
                        //                    Action = s.Reminder.SetupAction,
                        //                    Filter = s.Filter,
                        //                    Params = s.Params,
                        //                })
                        //                .ToList();
                        //            result = actionEntities
                        //                .Select(s =>
                        //                    _notificationSetupService
                        //                        .ProcessNotificationSetupAction(
                        //                            s.Action,
                        //                            s.Filter,
                        //                            s.Params
                        //                        )
                        //                        .Result
                        //                )
                        //                .ToList();
                        //        }
                        //        catch (Exception ex)
                        //        {
                        //            throw;
                        //        }
                        //    }
                        //    break;
                    }
                }
            }
        }
        return result;
    }

    private bool IsReminderSettingsValid(Reminder reminder)
    {
        var settings = reminder.SetupAction.ReminderSettings;

        if (settings.ReminderTime.HasValue)
        {
            return Math.Round((DateTime.Now.TimeOfDay - settings.ReminderTime.Value).TotalMinutes)
                == 0;
        }
        else
        {
            decimal interval = 0;
            TimeIntervalType intervalType = TimeIntervalType.All;
            double elapsed = 0;
            var reminderAddedOn = reminder.AddedOn;

            if (settings.TriggerInterval.HasValue)
            {
                interval = settings.TriggerInterval.Value;
                intervalType = settings.TriggerIntervalType.Value;
            }
            else
            {
                interval = settings.RecurrenceInterval.Value;
                intervalType = settings.RecurrenceIntervalType.Value;
            }

            switch (intervalType)
            {
                case TimeIntervalType.Second:
                    elapsed = (DateTime.Now - reminderAddedOn).TotalSeconds;
                    break;
                case TimeIntervalType.Minute:
                    elapsed = (DateTime.Now - reminderAddedOn).TotalMinutes;
                    break;
                case TimeIntervalType.Hour:
                    elapsed = (DateTime.Now - reminderAddedOn).TotalHours;
                    break;
                case TimeIntervalType.Day:
                    elapsed = (DateTime.Now - reminderAddedOn).TotalDays;
                    break;
                case TimeIntervalType.Week:
                    elapsed = (DateTime.Now - reminderAddedOn).TotalDays / 7;
                    break;
                case TimeIntervalType.Month:
                    elapsed = (DateTime.Now - reminderAddedOn).TotalDays / 30;
                    break;
                case TimeIntervalType.Year:
                    elapsed = (DateTime.Now - reminderAddedOn).TotalDays / 365;
                    break;
            }

            return Math.Round((decimal)elapsed % interval) == 0;
        }
    }

    public async Task<bool> IsReminderApplicable(ReminderEntityModel model)
    {
        var condition = model.Reminder.SetupAction.ReminderSettings.PostponeCondition;
        var filters = new List<FilterData>() { condition };
        var expression = (await filters.GetExpression<dynamic>()).Compile();
        var entities = new List<dynamic> { model.Params[0] };
        return !entities.Any(expression);
    }
}
