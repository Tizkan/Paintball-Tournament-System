using System.ComponentModel.DataAnnotations;

namespace Paintball.Web.Models.ViewModels;

public class RefereeMatchVM
{
    public long MatchId { get; set; }
    public string GroupName { get; set; } = "";
    public string CourtName { get; set; } = "";
    public string TimeSlotString { get; set; } = "";
    public string DateString { get; set; } = "";
    public string TeamAName { get; set; } = "";
    public string TeamACode { get; set; } = "";
    public string TeamACaptain { get; set; } = "";
    public string TeamBName { get; set; } = "";
    public string TeamBCode { get; set; } = "";
    public string TeamBCaptain { get; set; } = "";
    public int? ScoreA { get; set; }
    public int? ScoreB { get; set; }
    public bool IsFinal { get; set; }
    public bool IsPendingApproval { get; set; }
    public string ResultStatus { get; set; } = "Chưa diễn ra"; // "Draft", "Final", "Chưa nhập"
    public bool CanEdit => !IsFinal && !IsPendingApproval;
}

public class EnterScoreVM
{
    public long MatchId { get; set; }
    public string TeamAName { get; set; } = "";
    public string TeamACode { get; set; } = "";
    public string TeamBName { get; set; } = "";
    public string TeamBCode { get; set; } = "";
    public string GroupName { get; set; } = "";
    public string CourtName { get; set; } = "";
    public string TimeSlotString { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập điểm Đội A.")]
    [Range(0, 99, ErrorMessage = "Điểm từ 0 đến 99.")]
    [Display(Name = "Điểm Đội A")]
    public int ScoreA { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập điểm Đội B.")]
    [Range(0, 99, ErrorMessage = "Điểm từ 0 đến 99.")]
    [Display(Name = "Điểm Đội B")]
    public int ScoreB { get; set; }

    public bool IsFinal { get; set; }
    public bool IsPendingApproval { get; set; }
    public bool SubmitForApproval { get; set; }
    public bool CanEdit => !IsFinal && !IsPendingApproval;
}
