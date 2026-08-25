using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace Base.Application.Attributes;

[AttributeUsage(AttributeTargets.Class)]
public class ControllerNameAttribute(string name) : Attribute
{
    public string Name { get; } = name;
}

public class ControllerNameAttributeConvention : IControllerModelConvention
{
    public void Apply(ControllerModel controller)
    {
        var controllerNameAttribute = controller.Attributes.OfType<ControllerNameAttribute>().SingleOrDefault();
        if (controllerNameAttribute != null)
        {
            controller.ControllerName = controllerNameAttribute.Name;
        }
    }
}
