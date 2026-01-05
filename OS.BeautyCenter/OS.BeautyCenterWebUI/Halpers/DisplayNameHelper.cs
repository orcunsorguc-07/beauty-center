using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.Reflection;

namespace KB.Helpers;

public static class DisplayNameHelper
{
    public static string GetControllerDisplayName(ActionContext context)
    {
        var controllerType = ((ControllerActionDescriptor)context.ActionDescriptor).ControllerTypeInfo;
        var displayName = controllerType.GetCustomAttribute<DisplayNameAttribute>()?.DisplayName;

        return displayName ?? context.RouteData.Values["controller"].ToString();
    }

    public static string GetActionDisplayName(ActionContext context)
    {
        var controllerType = ((ControllerActionDescriptor)context.ActionDescriptor).ControllerTypeInfo;
        var actionName = context.RouteData.Values["action"].ToString();
        var method = controllerType.GetMethods().FirstOrDefault(m =>
            m.Name.Equals(actionName, StringComparison.InvariantCultureIgnoreCase));

        var displayName = method?.GetCustomAttribute<DisplayNameAttribute>()?.DisplayName;

        return displayName ?? actionName;
    }
}
