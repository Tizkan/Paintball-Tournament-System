using System.ComponentModel.DataAnnotations;

namespace Paintball.Web.Models.ViewModels;

public class AssistantChatRequest
{
    [Required(ErrorMessage = "Vui lòng nhập câu hỏi.")]
    [MaxLength(1000, ErrorMessage = "Câu hỏi tối đa 1000 ký tự.")]
    public string Message { get; set; } = "";

    public List<AssistantHistoryItem> History { get; set; } = new();
}

public class AssistantHistoryItem
{
    public string Role { get; set; } = "user";
    public string Text { get; set; } = "";
}

public class AssistantQuickLink
{
    public string Label { get; set; } = "";
    public string Url { get; set; } = "";
}

public class SupportContactInfo
{
    public string DepartmentName { get; set; } = "Bộ phận CSND & Hỗ trợ Paintball League";
    public string Email { get; set; } = "btc@paintballleague.vn";
    public string Hotline { get; set; } = "0900 123 456";
    public string WorkingHours { get; set; } = "07:30 – 18:00 hàng ngày";
    public string MailtoUrl { get; set; } = "";
    public string PrefilledSummary { get; set; } = "";
}

public class AssistantChatResponse
{
    public string Answer { get; set; } = "";
    public bool NeedsSupport { get; set; }
    public bool OutOfScope { get; set; }
    public string? EscalationReason { get; set; }
    public string Source { get; set; } = "local";
    public List<AssistantQuickLink> QuickLinks { get; set; } = new();
    public SupportContactInfo? SupportContact { get; set; }
}
