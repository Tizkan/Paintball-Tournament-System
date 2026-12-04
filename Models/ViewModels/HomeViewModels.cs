namespace Paintball.Web.Models.ViewModels;

public class HomePageVM
{
    public bool DatabaseAvailable { get; set; } = true;
    public string TournamentName { get; set; } = "";
    public string TournamentStatus { get; set; } = "";
    public string TournamentDescription { get; set; } = "";
    public int TournamentMaxTeams { get; set; }
    public int TournamentGroupCount { get; set; }
    public DateTime? RegistrationStart { get; set; }
    public DateTime? RegistrationEnd { get; set; }

    public int TotalTournaments { get; set; }
    public int TotalTeams { get; set; }
    public int TotalAthletes { get; set; }
    public int TotalMatches { get; set; }
    public int TotalCourts { get; set; }

    public string StandingsGroupName { get; set; } = "";
    public HomeFeaturedMatchVM? FeaturedMatch { get; set; }
    public List<PublicStandingRowVM> TopStandings { get; set; } = new();
    public List<HomeFeaturedMatchVM> RecentMatches { get; set; } = new();
    public List<HomeTeamCardVM> FeaturedTeams { get; set; } = new();
    public List<PublicTournamentVM> PublicTournaments { get; set; } = new();
    public List<PublicScheduleVM> PublicSchedules { get; set; } = new();
    public List<PublicGroupStandingsVM> PublicStandings { get; set; } = new();
    public List<PublicTeamCardVM> PublicTeams { get; set; } = new();
}

public class HomeFeaturedMatchVM
{
    public string GroupName { get; set; } = "";
    public string CourtName { get; set; } = "";
    public string DateString { get; set; } = "";
    public string TimeString { get; set; } = "";
    public string Status { get; set; } = "";
    public bool IsFinal { get; set; }
    public string TeamAName { get; set; } = "";
    public string TeamACode { get; set; } = "";
    public string TeamACaptain { get; set; } = "";
    public string TeamBName { get; set; } = "";
    public string TeamBCode { get; set; } = "";
    public string TeamBCaptain { get; set; } = "";
    public int? ScoreA { get; set; }
    public int? ScoreB { get; set; }
}

public class HomeTeamCardVM
{
    public long Id { get; set; }
    public string Name { get; set; } = "";
    public string Code { get; set; } = "";
    public string CaptainName { get; set; } = "";
    public int AthleteCount { get; set; }
}
