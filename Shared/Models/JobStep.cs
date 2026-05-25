namespace Shared.Models;

public class JobStep
{
    public int Id { get; set; }
    public int JobDefinitionId { get; set; }
    public int StepOrder { get; set; }
    public string StepType { get; set; } = "";
    public string ConfigJson { get; set; } = "";
}