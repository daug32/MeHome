using Common.Configuration.Helpers;
using Hangfire;
using Scheduler.Hangfire;

namespace MeHome.InternalApi;

internal static class Program
{
    private static async Task<int> Main( string[] args )
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder( args );
        builder.Configuration.AddCommonConfiguration();

        builder.Services.AddControllers();
        builder.Services.AddAntiforgery();
        builder.Services.AddHangfireScheduler( builder.Configuration );

        await using WebApplication app = builder.Build();
        app.MapControllers();
        app.MapHangfireDashboardWithNoAuthorizationFilters( "/hangfire" );

        await app.RunAsync();
        return 0;
    }
}
