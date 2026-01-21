namespace JsonDispatcherMaui.Models;

public enum ActivityType { Club, Seminar }
public enum WeekDay { Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday }

public sealed class StudentActivity
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    public ActivityType Type { get; set; }
    public string Title { get; set; } = "";
    public string Faculty { get; set; } = "";
    public string Department { get; set; } = "";

    public WeekDay DayOfWeek { get; set; }
    public string StartTime { get; set; } = "00:00"; // "HH:mm"

    public string HeadmanFullName { get; set; } = "";
    public int TargetCourse { get; set; } = 1;
    public string Topic { get; set; } = "";
    public string LeaderFullName { get; set; } = "";
}
