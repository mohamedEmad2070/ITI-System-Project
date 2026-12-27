using Microsoft.AspNetCore.Mvc.Rendering;

namespace ITI_System_Project.Models;

public record ReportFilter(string Name, string Label, List<SelectListItem> Options);

public class ReportViewModel
{
    public string Title { get; init; } = "";
    public List<ReportFilter> Filters { get; init; } = new();
    public string? Error { get; set; }

    // null until the user chooses the values and runs the report
    public List<string>? Columns { get; set; }
    public List<List<string>> Rows { get; } = new();
}

public class ExamReportViewModel
{
    public ReportFilter Exam { get; init; } = null!;
    public List<IGrouping<int, ExamQuestionRow>>? Questions { get; set; }
}
