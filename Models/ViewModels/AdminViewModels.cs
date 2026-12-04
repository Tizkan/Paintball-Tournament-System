using System.ComponentModel.DataAnnotations;

namespace Paintball.Web.Models.ViewModels;

public class AdminDashboardVM
{
    public int TotalTournaments { get; set; }
    public int TotalTeams { get; set; }
    public int PendingRegistrations { get; set; }
    public int TotalMatches { get; set; }
    public List<AdminTournamentItemVM> Tournaments { get; set; } = new();
    public List<AdminRegItemVM> RecentRegistrations { get; set; } = new();
}

public class AdminTournamentItemVM
{
    public long Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public string Status { get; set; } = "";
    public int MaxTeams { get; set; }
    public int RegisteredTeams { get; set; }
    public int GroupCount { get; set; }
    public DateTime RegistrationStart { get; set; }
    public DateTime RegistrationEnd { get; set; }
    public int PointsWin { get; set; } = 3;
    public int PointsDraw { get; set; } = 1;
    public int PointsLoss { get; set; } = 0;
}

public class EditTournamentVM
{
    public long Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên giải đấu.")]
    [MaxLength(150)]
    public string Name { get; set; } = "";

    public string? Description { get; set; }
    public DateTime RegistrationStart { get; set; }
    public DateTime RegistrationEnd { get; set; }

    [Range(2, 64)]
    public int MaxTeams { get; set; } = 16;

    [Range(1, 16)]
    public int GroupCount { get; set; } = 2;

    public string Status { get; set; } = "RegistrationOpen";
    public int PointsWin { get; set; } = 3;
    public int PointsDraw { get; set; } = 1;
    public int PointsLoss { get; set; } = 0;
}

public class AdminRegItemVM
{
    public long Id { get; set; }
    public string TeamName { get; set; } = "";
    public string TeamCode { get; set; } = "";
    public string CaptainName { get; set; } = "";
    public string Contact { get; set; } = "";
    public string TournamentName { get; set; } = "";
    public DateTime SubmittedAt { get; set; }
    public string Status { get; set; } = "Pending";
    public string? RejectReason { get; set; }
}

public class AdminUserItemVM
{
    public long Id { get; set; }
    public string FullName { get; set; } = "";
    public string LoginId { get; set; } = "";
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string Role { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public class AdminTeamItemVM
{
    public long Id { get; set; }
    public string Name { get; set; } = "";
    public string Code { get; set; } = "";
    public string CaptainName { get; set; } = "";
    public string Contact { get; set; } = "";
    public int AthleteCount { get; set; }
    public List<string> Athletes { get; set; } = new();
    public int RegistrationCount { get; set; }
}

public class AdminMatchItemVM
{
    public long Id { get; set; }
    public long? ResultId { get; set; }
    public bool IsFinal { get; set; }
    public long TournamentId { get; set; }
    public long? CourtId { get; set; }
    public string DayValue { get; set; } = "";
    public string StartTimeValue { get; set; } = "";
    public string EndTimeValue { get; set; } = "";
    public string TournamentName { get; set; } = "";
    public string GroupName { get; set; } = "";
    public string CourtName { get; set; } = "";
    public string DateString { get; set; } = "";
    public string TimeSlotString { get; set; } = "";
    public string TeamAName { get; set; } = "";
    public string TeamACode { get; set; } = "";
    public string TeamBName { get; set; } = "";
    public string TeamBCode { get; set; } = "";
    public string RefereeName { get; set; } = "Chưa phân công";
    public bool Published { get; set; }
    public int? ScoreA { get; set; }
    public int? ScoreB { get; set; }
    public string ResultStatus { get; set; } = "Chưa đấu";
}

public class CreateScheduleMatchVM
{
    public long TournamentId { get; set; }
    public long? GroupId { get; set; }
    public long TeamAId { get; set; }
    public long TeamBId { get; set; }
    public long? CourtId { get; set; }
    public DateOnly Day { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public TimeOnly StartTime { get; set; } = new TimeOnly(8, 0);
    public TimeOnly EndTime { get; set; } = new TimeOnly(9, 0);
    public long? MainRefereeId { get; set; }
    public bool Published { get; set; } = true;
}

public class EditScheduleTimeVM
{
    public long Id { get; set; }
    public long? CourtId { get; set; }
    public long? MainRefereeId { get; set; }
    public DateOnly Day { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public bool Published { get; set; } = true;
}

public class AdminCourtItemVM
{
    public long Id { get; set; }
    public string Name { get; set; } = "";
    public string? Province { get; set; }
    public string? Address { get; set; }
    public string TournamentName { get; set; } = "";
    public bool Available { get; set; }
    public int SlotCount { get; set; }
}

public class CreateCourtVM
{
    public long TournamentId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên sân.")]
    [MaxLength(100)]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập tỉnh/thành phố.")]
    [MaxLength(100)]
    public string Province { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập địa chỉ cụ thể.")]
    [MaxLength(300)]
    public string Address { get; set; } = "";

    public bool Available { get; set; } = true;
}

public class CreateTournamentVM
{
    [Required(ErrorMessage = "Vui lòng nhập tên giải đấu.")]
    [Display(Name = "Tên giải đấu")]
    [MaxLength(150)]
    public string Name { get; set; } = "";

    [Display(Name = "Mô tả giải đấu")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Chọn ngày bắt đầu đăng ký.")]
    [Display(Name = "Bắt đầu đăng ký")]
    public DateTime RegistrationStart { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "Chọn ngày kết thúc đăng ký.")]
    [Display(Name = "Kết thúc đăng ký")]
    public DateTime RegistrationEnd { get; set; } = DateTime.Now.AddDays(14);

    [Required(ErrorMessage = "Nhập số lượng đội tối đa.")]
    [Range(2, 64, ErrorMessage = "Số đội từ 2 đến 64.")]
    [Display(Name = "Số đội tối đa")]
    public int MaxTeams { get; set; } = 16;

    [Display(Name = "Điểm thắng")]
    public int PointsWin { get; set; } = 3;

    [Display(Name = "Điểm hòa")]
    public int PointsDraw { get; set; } = 1;

    [Display(Name = "Điểm thua")]
    public int PointsLoss { get; set; } = 0;
}

public class SubmitTournamentRequestVM
{
    [Required, MaxLength(100)] public string OrganizerName { get; set; } = "";
    [Required, EmailAddress, MaxLength(200)] public string OrganizerEmail { get; set; } = "";
    [Required, MaxLength(50)] public string OrganizerLoginId { get; set; } = "";
    [Required, MaxLength(150)] public string TournamentName { get; set; } = "";
    public string? Description { get; set; }
    [DataType(DataType.Date)] public DateTime RegistrationStart { get; set; } = DateTime.Today;
    [DataType(DataType.Date)] public DateTime RegistrationEnd { get; set; } = DateTime.Today.AddDays(14);
    [Range(2, 64)] public int MaxTeams { get; set; } = 16;
    public int PointsWin { get; set; } = 3;
    public int PointsDraw { get; set; } = 1;
    public int PointsLoss { get; set; }
    [Required, MaxLength(100)] public string CourtName { get; set; } = "";
    [Required, MaxLength(100)] public string Province { get; set; } = "";
    [Required, MaxLength(300)] public string CourtAddress { get; set; } = "";
}
