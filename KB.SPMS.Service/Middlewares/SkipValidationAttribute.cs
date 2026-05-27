namespace KB.SPMS.Service.Middlewares;

[AttributeUsage(AttributeTargets.Method)]
public sealed class SkipValidationAttribute : Attribute
{
}
