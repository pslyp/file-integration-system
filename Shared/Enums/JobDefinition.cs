using Shared.Enums;

public class JobDefinition
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public bool Enabled { get; set; }
    public string CronExpression { get; set; } = "";
    public JobDirection Direction { get; set; }
    public JobStatus Status { get; set; }
    public DateTime? LastRunAt { get; set; }
}