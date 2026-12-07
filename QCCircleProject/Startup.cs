using Hangfire;
using Microsoft.Owin;
using Owin;
using QCCircleProject.Utilities;  

[assembly: OwinStartup(typeof(QCCircleProject.Startup))]

namespace QCCircleProject
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            GlobalConfiguration.Configuration
                .UseSqlServerStorage("QCCircleProjectDBcontext");

            app.UseHangfireDashboard();
            app.UseHangfireServer();

            RecurringJob.AddOrUpdate<UrmiPayrollDataSync>(
                "urmi-payroll-sync",
                job => job.SyncPayrollData(),
                Cron.Daily(2));  
        }
    }
}