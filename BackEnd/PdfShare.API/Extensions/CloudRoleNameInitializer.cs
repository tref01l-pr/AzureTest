using Microsoft.ApplicationInsights.Channel;
using Microsoft.ApplicationInsights.Extensibility;

namespace PdfShare.API.Extensions;

public sealed class CloudRoleNameInitializer(string roleName) : ITelemetryInitializer
{
    public void Initialize(ITelemetry telemetry) => telemetry.Context.Cloud.RoleName = roleName;
}
