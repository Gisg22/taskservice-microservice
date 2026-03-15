using TaskService.Models;

namespace TaskService.Services;

public static class TaskFilterService
{
    public static List<BugReportTask> GetHighSeverityIncompleteBugs(IEnumerable<BaseTask> tasks)
    {
        return tasks
            .OfType<BugReportTask>()
            .Where(task => !task.IsCompleted && task.SeverityLevel == "High")
            .OrderByDescending(task => task.CreatedAt)
            .ToList();
    }

    public static int GetTotalEstimatedHoursForIncompleteFeatures(IEnumerable<BaseTask> tasks)
    {
        return tasks
            .OfType<FeatureRequestTask>()
            .Where(task => !task.IsCompleted)
            .Sum(task => task.EstimatedHours);
    }
}