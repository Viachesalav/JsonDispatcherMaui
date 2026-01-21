using System.Globalization;
using JsonDispatcherMaui.Models;

namespace JsonDispatcherMaui.ViewModels;

public sealed class EditViewModel : BaseViewModel
{
    private ActivityType _type;
    private string _title = "";
    private string _faculty = "";
    private string _department = "";
    private WeekDay _dayOfWeek;
    private TimeSpan _startTimeValue;
    private string _headmanFullName = "";
    private int _targetCourse = 1;
    private string _topic = "";
    private string _leaderFullName = "";

    public bool IsEditMode { get; }
    public string PageTitle => IsEditMode ? "Редагування" : "Додавання";

    public List<ActivityType> TypeItems { get; } = new() { ActivityType.Club, ActivityType.Seminar };
    public List<WeekDay> DayItems { get; } = new()
    {
        WeekDay.Monday, WeekDay.Tuesday, WeekDay.Wednesday, WeekDay.Thursday,
        WeekDay.Friday, WeekDay.Saturday, WeekDay.Sunday
    };
    public List<int> CourseItems { get; } = new() { 1, 2, 3, 4, 5, 6 };

    public ActivityType Type { get => _type; set => SetProperty(ref _type, value); }
    public string Title { get => _title; set => SetProperty(ref _title, value); }
    public string Faculty { get => _faculty; set => SetProperty(ref _faculty, value); }
    public string Department { get => _department; set => SetProperty(ref _department, value); }
    public WeekDay DayOfWeek { get => _dayOfWeek; set => SetProperty(ref _dayOfWeek, value); }

    // Для TimePicker
    public TimeSpan StartTimeValue { get => _startTimeValue; set => SetProperty(ref _startTimeValue, value); }

    public string HeadmanFullName { get => _headmanFullName; set => SetProperty(ref _headmanFullName, value); }
    public int TargetCourse { get => _targetCourse; set => SetProperty(ref _targetCourse, value); }
    public string Topic { get => _topic; set => SetProperty(ref _topic, value); }
    public string LeaderFullName { get => _leaderFullName; set => SetProperty(ref _leaderFullName, value); }

    public EditViewModel(StudentActivity source, bool isEditMode)
    {
        IsEditMode = isEditMode;

        Type = source.Type;
        Title = source.Title;
        Faculty = source.Faculty;
        Department = source.Department;
        DayOfWeek = source.DayOfWeek;

        // JSON містить "HH:mm"
        if (!TimeSpan.TryParseExact(source.StartTime, @"hh\:mm", CultureInfo.InvariantCulture, out var ts))
            ts = new TimeSpan(0, 0, 0);
        StartTimeValue = ts;

        HeadmanFullName = source.HeadmanFullName;
        TargetCourse = source.TargetCourse;
        Topic = source.Topic;
        LeaderFullName = source.LeaderFullName;
    }

    public bool TryValidate(out string error)
    {
        if (string.IsNullOrWhiteSpace(Title)) { error = "Поле 'Назва' не може бути порожнім."; return false; }
        if (string.IsNullOrWhiteSpace(Faculty)) { error = "Поле 'Факультет' не може бути порожнім."; return false; }
        if (string.IsNullOrWhiteSpace(Department)) { error = "Поле 'Кафедра' не може бути порожнім."; return false; }
        if (string.IsNullOrWhiteSpace(HeadmanFullName)) { error = "Поле 'Староста' не може бути порожнім."; return false; }
        if (string.IsNullOrWhiteSpace(LeaderFullName)) { error = "Поле 'Керівник' не може бути порожнім."; return false; }
        if (string.IsNullOrWhiteSpace(Topic)) { error = "Поле 'Тематика' не може бути порожнім."; return false; }
        if (TargetCourse < 1 || TargetCourse > 6) { error = "Курс має бути в діапазоні 1..6."; return false; }

        error = "";
        return true;
    }

    public void ApplyTo(StudentActivity target)
    {
        target.Type = Type;
        target.Title = Title.Trim();
        target.Faculty = Faculty.Trim();
        target.Department = Department.Trim();
        target.DayOfWeek = DayOfWeek;
        target.StartTime = StartTimeValue.ToString(@"hh\:mm", CultureInfo.InvariantCulture);
        target.HeadmanFullName = HeadmanFullName.Trim();
        target.TargetCourse = TargetCourse;
        target.Topic = Topic.Trim();
        target.LeaderFullName = LeaderFullName.Trim();
    }
}
