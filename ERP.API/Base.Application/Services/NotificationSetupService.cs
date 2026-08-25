using System.Collections;
using System.Text;
using AutoMapper;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.Notification;
using Base.Domain.Entities.System;
using Base.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Base.Application.Services;

public class NotificationSetupService(
    IBaseRepository<NotificationSetup> notificationSetupRepository,
    IBaseRepository<NotificationSetupAction> notificationSetupActionRepository,
    UserService userService,
    IMapper mapper,
    IActionGroupRepository actionGroupRepository
)
    : /*BaseService<NotificationSetup>, */
    //object(notificationSetupRepository),
    INotificationSetupService
{
    public async Task<
        List<NotificationSetupActionModel>
    > GetNotificationSetupActionsByModuleActionAsync(
        string moduleId,
        int actionId,
        NotificationSetupType type,
        ActionGroupFilterModel filter,
        params dynamic[] variables
    )
    {
        var actions = await notificationSetupActionRepository
            .GetAsQueryable(f => f.ActionId == actionId)
            .Include(i => i.Setup)
            .Where(w => w.Setup.For == moduleId && w.Setup.Type == type)
            .ToListAsync();
        return actions
            .Select(s => ProcessNotificationSetupAction(s, filter, variables).Result)
            .ToList();
    }

    public async Task<NotificationSetupActionModel> ProcessNotificationSetupAction(
        NotificationSetupAction action,
        ActionGroupFilterModel filter,
        dynamic[] variables
    )
    {
        var model = mapper.Map<NotificationSetupActionModel>(action);
        if (model.ForEmail)
        {
            model.EmailSubject = GetFormattedString(model.EmailSubject, variables);
            model.EmailBody = GetFormattedString(model.EmailBody, variables);
        }
        if (model.ForSMS)
            model.SMSContent = GetFormattedString(model.SMSContent, variables);
        if (model.ForPush)
            model.PushContent = GetFormattedString(model.PushContent, variables);

        if (!string.IsNullOrEmpty(model.TargetRecipient))
        {
            switch (model.TargetRecipientType)
            {
                case NotificationRecipientType.Object:
                    var index = Convert.ToInt32(model.TargetRecipient) - 1;
                    model.RecipientList = new List<string>() { variables[index] };
                    break;
                case NotificationRecipientType.Role:
                    //model.RecipientList = (
                    //    await userService.GetUsersByActionGroupFilterAsync(
                    //        model.TargetRecipient,
                    //        filter
                    //    )
                    //)
                    //    .Select(s => s.Email)
                    //    .ToList();
                    break;
                case NotificationRecipientType.User:
                    model.RecipientList = new List<string>()
                    {
                        (await userService.FindByIdAsync(model.TargetRecipient)).Email,
                    };
                    break;
                case NotificationRecipientType.ActionGroup:
                    //var actionGroup = await actionGroupRepository.GetByIdAsync(
                    //    Convert.ToInt32(model.TargetRecipient)
                    //);
                    //var recipientList = new List<string>();
                    //switch (actionGroup.EntityType)
                    //{
                    //    case ApprovalEntityType.Role:
                    //        model.RecipientList = (
                    //            await userService.GetUsersByActionGroupFilterAsync(
                    //                actionGroup.Entities,
                    //                filter
                    //            )
                    //        )
                    //            .Select(s => s.Email)
                    //            .ToList();
                    //        break;
                    //    case ApprovalEntityType.User:
                    //        model.RecipientList = (
                    //            await userService.GetUsersByIdsAsync(actionGroup.Entities)
                    //        )
                    //            .Select(s => s.Email)
                    //            .ToList();
                    //        break;
                    //}
                    break;
            }
        }
        if (!string.IsNullOrEmpty(model.AdditionalTargetRecipient))
        {
            switch (model.AdditionalTargetRecipientType)
            {
                case NotificationRecipientType.Object:
                    var index = Convert.ToInt32(model.AdditionalTargetRecipient) - 1;
                    model.AdditionalRecipientList = new List<string>() { variables[index] };
                    break;
                case NotificationRecipientType.Role:
                    //model.AdditionalRecipientList = (
                    //    await userService.GetUsersByActionGroupFilterAsync(
                    //        model.AdditionalTargetRecipient,
                    //        filter
                    //    )
                    //)
                    //    .Select(s => s.Email)
                    //    .ToList();
                    break;
                case NotificationRecipientType.User:
                    model.AdditionalRecipientList = new List<string>()
                    {
                        (await userService.FindByIdAsync(model.AdditionalTargetRecipient)).Email,
                    };
                    break;
                case NotificationRecipientType.ActionGroup:
                    //var actionGroup = await actionGroupRepository.GetByIdAsync(
                    //    Convert.ToInt32(model.AdditionalTargetRecipient)
                    //);
                    //var recipientList = new List<string>();
                    //switch (actionGroup.EntityType)
                    //{
                    //    case ApprovalEntityType.Role:
                    //        model.AdditionalRecipientList = (
                    //            await userService.GetUsersByActionGroupFilterAsync(
                    //                actionGroup.Entities,
                    //                filter
                    //            )
                    //        )
                    //            .Select(s => s.Email)
                    //            .ToList();
                    //        break;
                    //    case ApprovalEntityType.User:
                    //        model.AdditionalRecipientList = (
                    //            await userService.GetUsersByIdsAsync(actionGroup.Entities)
                    //        )
                    //            .Select(s => s.Email)
                    //            .ToList();
                    //        break;
                    //}
                    break;
            }
        }
        return model;
    }

    public string GetFormattedString(string format, params dynamic[] variables)
    {
        var builder = new StringBuilder();
        int dotIndex,
            listIndex,
            listEndIndex,
            variableIndex;
        string row,
            listProperty,
            propertyName,
            variableNumber;

        if (format.Contains("<list>"))
        {
            while (format.Contains("<list>"))
            {
                listIndex = format.IndexOf("<list>");
                builder.Append(ExtractPropertyValues(format.Substring(0, listIndex), variables));
                listEndIndex = format.IndexOf("</list>");
                row = format.Substring(listIndex + 6, listEndIndex - listIndex - 6);

                int index,
                    endIndex;
                index = row.IndexOf("<prop>");
                endIndex = row.IndexOf("</prop>");
                listProperty = row.Substring(index + 6, endIndex - index - 6);
                dotIndex = listProperty.IndexOf('.');
                variableNumber = listProperty.Substring(0, dotIndex);
                variableIndex = int.Parse(variableNumber) - 1;
                var variable = variables[variableIndex];
                var list = (IList)variable;
                row = row.Replace(variableNumber, "1");
                foreach (var item in list)
                {
                    builder.Append(ExtractPropertyValues(row, item));
                }

                format = format.Substring(listEndIndex + 7, format.Length - listEndIndex - 7);
            }
            if (format.Length > 0)
                builder.Append(ExtractPropertyValues(format, variables));
        }
        else
            builder.Append(ExtractPropertyValues(format, variables));

        return builder.ToString().Trim();
    }

    private string ExtractPropertyValues(string format, params dynamic[] variables)
    {
        var builder = new StringBuilder();
        int index,
            endIndex,
            dotIndex;

        while (format.Contains("<prop>"))
        {
            string word,
                variableNumber,
                propertyName = string.Empty,
                result;
            int variableIndex;

            index = format.IndexOf("<prop>");
            builder.Append(format.Substring(0, index));
            endIndex = format.IndexOf("</prop>");
            word = format.Substring(index + 6, endIndex - index - 6);
            dotIndex = word.IndexOf('.');
            if (dotIndex > 0) // property of variable
            {
                variableNumber = word.Substring(0, dotIndex);
                propertyName = word.Substring(dotIndex + 1, word.Length - dotIndex - 1);
            }
            else
                variableNumber = word; // variable

            variableIndex = int.Parse(variableNumber) - 1;

            if (string.IsNullOrEmpty(propertyName))
                result = Convert.ToString(variables[variableIndex]);
            else
            {
                var variable = variables[variableIndex];
                result = Convert.ToString(
                    variable.GetType().GetProperty(propertyName).GetValue(variable, null)
                );
            }
            builder.Append(string.Format("{0}", result));
            format = format.Substring(endIndex + 7, format.Length - endIndex - 7);
        }
        if (format.Length > 0)
            builder.Append(format);
        return builder.ToString();
    }
}
