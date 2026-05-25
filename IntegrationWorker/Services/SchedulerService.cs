using Microsoft.EntityFrameworkCore;
using Quartz;
using Shared.Data;

public class SchedulerService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ISchedulerFactory _schedulerFactory;

    public SchedulerService(IServiceProvider serviceProvider, ISchedulerFactory schedulerFactory)
    {
        _serviceProvider = serviceProvider;
        _schedulerFactory = schedulerFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var scheduler = await _schedulerFactory.GetScheduler();

        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _serviceProvider.CreateScope();

            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var jobs = await db.Jobs
                .Where(x => x.Enabled)
                .ToListAsync();

            foreach (var job in jobs)
            {
                var jobKey = new JobKey(job.Id.ToString());

                if (await scheduler.CheckExists(jobKey))
                    continue;

                var quartzJob = JobBuilder.Create<SendJob>()
                    .WithIdentity(jobKey)
                    .UsingJobData("JobId", job.Id)
                    .Build();

                var trigger = TriggerBuilder.Create()
                    .WithIdentity($"{job.Id}-trigger")
                    .WithCronSchedule(job.CronExpression)
                    .Build();

                await scheduler.ScheduleJob(quartzJob, trigger);

                Console.WriteLine($"Scheduled: {job.Name}");
            }

            await Task.Delay(5000, stoppingToken);
        }
    }
}