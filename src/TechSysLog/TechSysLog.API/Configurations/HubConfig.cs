namespace TechSysLog.API.Configurations
{
    public static class HubConfig
    {
        public static void AddHubConfiguration(IServiceCollection services)
        {
            services.AddSignalR(signal =>
            {
                signal.EnableDetailedErrors = true;
            });
        }
    }
}
