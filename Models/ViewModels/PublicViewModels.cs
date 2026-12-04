namespace Paintball.Web.Models.ViewModels;

public class PublicTournamentVM
{
    public long Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public string Status { get; set; } = "";
    public string Format { get; set; } = "RoundRobin";
    public int MaxTeams { get; set; }
    public int RegisteredTeamsCount { get; set; }
    public DateTime RegistrationStart { get; set; }
    public DateTime RegistrationEnd { get; set; }
}

public class PublicScheduleVM
{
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
    public string Status { get; set; } = "Sắp diễn ra"; // "Đã kết thúc", "Đang diễn ra", "Sắp diễn ra"
}

public class PublicGroupStandingsVM
{
    public string GroupName { get; set; } = "";
    public List<PublicStandingRowVM> Rows { get; set; } = new();
}

public class PublicStandingRowVM
{
    public int Rank { get; set; }
    public string TeamName { get; set; } = "";
    public string TeamCode { get; set; } = "";
    public int Played { get; set; }
    public int Won { get; set; }
    public int Drawn { get; set; }
    public int Lost { get; set; }
    public int Points { get; set; }
    public int ScoreFor { get; set; }
    public int ScoreAgainst { get; set; }
    public int Difference => ScoreFor - ScoreAgainst;
}

public class PublicTeamCardVM
{
    public long Id { get; set; }
    public string Name { get; set; } = "";
    public string Code { get; set; } = "";
    public string CaptainName { get; set; } = "";
    public string? Contact { get; set; }
    public int MemberCount { get; set; }
    public List<string> Members { get; set; } = new();
}
