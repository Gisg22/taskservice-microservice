namespace TaskService.Dtos;

public class CreateBugReportTaskDto
{
    public string Title { get; set; } = string.Empty;
    public string SeverityLevel { get; set; } = string.Empty;
}