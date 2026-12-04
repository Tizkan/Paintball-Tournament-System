using System.ComponentModel.DataAnnotations;

namespace Paintball.Web.Models.ViewModels;

public class CaptainDashboardVM
{
    public long? TeamId { get; set; }
    public string TeamName { get; set; } = "";
    public string TeamCode { get; set; } = "";
    public string CaptainName { get; set; } = "";
    public string? Contact { get; set; }
    public List<AthleteItemVM> Athletes { get; set; } = new();
    public List<CaptainTournamentRegVM> AvailableTournaments { get; set; } = new();
    public List<CaptainRegisteredTourVM> RegisteredTournaments { get; set; } = new();
    public List<PublicScheduleVM> UpcomingMatches { get; set; } = new();
}

public class AthleteItemVM
{
    public long Id { get; set; }
    public string FullName { get; set; } = "";
    public string? Contact { get; set; }
}

public class CreateTeamVM
{
    [Required(ErrorMessage = "Vui lòng nhập tên đội tuyển.")]
    [Display(Name = "Tên đội tuyển")]
    [MaxLength(100, ErrorMessage = "Tên đội tối đa 100 ký tự.")]
    public string Name { get; set; } = "";

    [Display(Name = "Thông tin liên hệ / SĐT")]
    [MaxLength(200)]
    public string? Contact { get; set; }
}

public class AddAthleteVM
{
    public long TeamId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập họ và tên vận động viên.")]
    [Display(Name = "Họ và tên")]
    [MaxLength(100)]
    public string FullName { get; set; } = "";

    [Display(Name = "Số điện thoại / Liên hệ")]
    [MaxLength(200)]
    public string? Contact { get; set; }
}

public class EditTeamVM
{
    public long TeamId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên đội tuyển.")]
    [Display(Name = "Tên đội tuyển")]
    [MaxLength(100, ErrorMessage = "Tên đội tối đa 100 ký tự.")]
    public string Name { get; set; } = "";

    [Display(Name = "Thông tin liên hệ / SĐT")]
    [MaxLength(200)]
    public string? Contact { get; set; }
}

public class EditAthleteVM
{
    public long Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập họ và tên vận động viên.")]
    [Display(Name = "Họ và tên")]
    [MaxLength(100)]
    public string FullName { get; set; } = "";

    [Display(Name = "Số điện thoại / Liên hệ")]
    [MaxLength(200)]
    public string? Contact { get; set; }
}

public class CaptainTournamentRegVM
{
    public long TournamentId { get; set; }
    public string TournamentName { get; set; } = "";
    public string Format { get; set; } = "";
    public DateTime RegistrationStart { get; set; }
    public DateTime RegistrationEnd { get; set; }
    public int MaxTeams { get; set; }
    public int RegisteredCount { get; set; }
    public bool IsRegistered { get; set; }
    public string? RegStatus { get; set; }
}

public class CaptainRegisteredTourVM
{
    public long RegistrationId { get; set; }
    public long TournamentId { get; set; }
    public string TournamentName { get; set; } = "";
    public string Status { get; set; } = "Pending";
    public DateTime SubmittedAt { get; set; }
    public string? RejectReason { get; set; }
}
