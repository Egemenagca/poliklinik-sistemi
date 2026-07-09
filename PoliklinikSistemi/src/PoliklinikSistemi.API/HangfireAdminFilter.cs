using Hangfire.Dashboard;

namespace PoliklinikSistemi.API;

/// <summary>
/// Hangfire dashboard'a yalnızca Admin rolündeki kullanıcıların erişimine izin verir.
/// </summary>
public class HangfireAdminFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();
        
        // Geliştirme kolaylığı için local/loopback isteklerine her zaman izin ver
        var connection = httpContext.Connection;
        if (connection.RemoteIpAddress == null || connection.LocalIpAddress == null)
        {
            return true;
        }
        if (connection.RemoteIpAddress.Equals(connection.LocalIpAddress) || System.Net.IPAddress.IsLoopback(connection.RemoteIpAddress))
        {
            return true;
        }

        return httpContext.User.Identity?.IsAuthenticated == true
               && httpContext.User.IsInRole("Admin");
    }
}
