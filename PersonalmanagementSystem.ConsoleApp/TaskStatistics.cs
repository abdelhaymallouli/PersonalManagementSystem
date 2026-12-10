namespace PersonalManagementSystem.ConsoleApp;

public record TaskStatistics(
	int Total,
	int Completed,
	int Pending,
	int Overdue,
	int HighPriorityPending)
{
	public double CompletionRate => Total == 0
		? 0
		: Math.Round((double)Completed / Total * 100, 1);
}