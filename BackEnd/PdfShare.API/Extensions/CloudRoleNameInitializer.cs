using Microsoft.ApplicationInsights.Channel;
using Microsoft.ApplicationInsights.Extensibility;

namespace PdfShare.API.Extensions;

// Container Apps gives no role name, so the Application Map would show the API as an unnamed node.
public sealed class CloudRoleNameInitializer(string roleName) : ITelemetryInitializer
{
    public void Initialize(ITelemetry telemetry) => telemetry.Context.Cloud.RoleName = roleName;
}
