using Quartz;

public class SendJob : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        Console.WriteLine("RUN JOB");

        await Task.Delay(1000);

        Console.WriteLine("JOB DONE");
    }
}