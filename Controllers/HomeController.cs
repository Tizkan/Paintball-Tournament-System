using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Paintball.Models;
using Paintball.Web.Data;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Paintball.Web.Models.ViewModels;

namespace Paintball.Controllers;

[AllowAnonymous]
public class HomeController : Controller
{
    private readonly AppDbContext _db;
    private readonly ILogger<HomeController> _logger;

    public HomeController(AppDbContext db, ILogger<HomeController> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var vm = new HomePageVM();
        try
        {
            if (!await _db.Database.CanConnectAsync())
            {
                vm.DatabaseAvailable = false;
                return View(vm);
            }

            vm.TotalTournaments = await _db.Tournaments.CountAsync();
            vm.TotalTeams = await _db.Teams.CountAsync();
            vm.TotalAthletes = await _db.Athletes.CountAsync();
            vm.TotalMatches = await _db.Matches.CountAsync(m => m.Published);
            vm.TotalCourts = await _db.Courts.CountAsync(c => c.Available);

            var tournaments = await _db.Tournaments.OrderByDescending(t => t.Id).ToListAsync();
            vm.PublicTournaments = tournaments.Select(t => new PublicTournamentVM
            {
                Id = t.Id,
                Name = t.Name,
                Description = t.Description,
                Status = GetStatusLabel(t.Status),
                Format = t.Format,
                MaxTeams = t.MaxTeams,
                RegisteredTeamsCount = _db.Registrations.Count(r => r.TournamentId == t.Id),
                RegistrationStart = t.RegistrationStart,
                RegistrationEnd = t.RegistrationEnd
            }).ToList();

            vm.PublicTeams = await _db.Teams
                .Include(t => t.Captain)
                .Include(t => t.Athletes)
                .OrderBy(t => t.Name)
                .Select(t => new PublicTeamCardVM
                {
                    Id = t.Id,
                    Name = t.Name,
                    Code = t.Name.Length >= 3 ? t.Name.Substring(0, 3).ToUpper() : t.Name.ToUpper(),
                    CaptainName = t.Captain != null ? t.Captain.FullName : "Chưa có",
                    Contact = t.Contact,
                    MemberCount = t.Athletes.Count,
                    Members = t.Athletes.Select(a => a.FullName).ToList()
                }).ToListAsync();
            var tournament = tournaments
                .Where(t => t.Status != TournamentStatus.Finished)
                .OrderByDescending(t => t.Id)
                .FirstOrDefault()
                ?? tournaments.OrderByDescending(t => t.Id).FirstOrDefault();

            if (tournament == null)
                return View(vm);

            vm.TournamentName = tournament.Name;
            vm.TournamentStatus = GetStatusLabel(tournament.Status);
            vm.TournamentDescription = string.IsNullOrWhiteSpace(tournament.Description)
                ? "Theo dõi lịch thi đấu, kết quả và bảng xếp hạng trực tuyến của giải đấu súng sơn chuyên nghiệp."
                : tournament.Description;
            vm.TournamentMaxTeams = tournament.MaxTeams;
            vm.TournamentGroupCount = tournament.GroupCount;
            vm.RegistrationStart = tournament.RegistrationStart;
            vm.RegistrationEnd = tournament.RegistrationEnd;

            var matches = await _db.Matches
                .Include(m => m.Group).ThenInclude(g => g.Tournament).ThenInclude(t => t.Rule)
                .Include(m => m.TeamA).ThenInclude(t => t.Captain)
                .Include(m => m.TeamA).ThenInclude(t => t.Athletes)
                .Include(m => m.TeamB).ThenInclude(t => t.Captain)
                .Include(m => m.TeamB).ThenInclude(t => t.Athletes)
                .Include(m => m.Slot).ThenInclude(s => s!.Court)
                .Include(m => m.Result)
                .ToListAsync();

            var tournamentMatches = matches.Where(m => m.Group?.TournamentId == tournament.Id).ToList();
            var publishedMatches = tournamentMatches.Where(m => m.Published).ToList();
            vm.PublicSchedules = matches.Where(m => m.Published)
                .OrderBy(m => m.Slot?.Day).ThenBy(m => m.Slot?.StartTime)
                .Select(m => new PublicScheduleVM
                {
                    GroupName = m.Group?.Name ?? "Bảng đấu",
                    CourtName = m.Slot?.Court?.Name ?? "Sân đấu",
                    TimeSlotString = m.Slot != null ? $"{m.Slot.StartTime:HH\\:mm} - {m.Slot.EndTime:HH\\:mm}" : "08:00 - 09:00",
                    DateString = m.Slot?.Day.ToString("dd/MM/yyyy") ?? "Chưa xếp ngày",
                    TeamAName = m.TeamA?.Name ?? "Đội A",
                    TeamACode = GetTeamCode(m.TeamA),
                    TeamACaptain = m.TeamA?.Athletes.OrderBy(a => a.Id).Select(a => a.FullName).FirstOrDefault() ?? m.TeamA?.Captain?.FullName ?? "Đội trưởng",
                    TeamBName = m.TeamB?.Name ?? "Đội B",
                    TeamBCode = GetTeamCode(m.TeamB),
                    TeamBCaptain = m.TeamB?.Athletes.OrderBy(a => a.Id).Select(a => a.FullName).FirstOrDefault() ?? m.TeamB?.Captain?.FullName ?? "Đội trưởng",
                    ScoreA = m.Result?.Status == ResultStatus.Final ? m.Result.ScoreA : null,
                    ScoreB = m.Result?.Status == ResultStatus.Final ? m.Result.ScoreB : null,
                    Status = m.Result == null ? "Sắp diễn ra" : m.Result.Status == ResultStatus.Final ? "Đã kết thúc" : m.Result.Status == ResultStatus.PendingApproval ? "Chờ BTC giải duyệt" : "Đang cập nhật"
                }).ToList();
            var today = DateOnly.FromDateTime(DateTime.Today);
            var now = TimeOnly.FromDateTime(DateTime.Now);
            var upcoming = publishedMatches
                .Where(m => m.Slot != null && (m.Slot.Day > today || (m.Slot.Day == today && m.Slot.StartTime >= now)))
                .OrderBy(m => m.Slot!.Day).ThenBy(m => m.Slot!.StartTime)
                .FirstOrDefault();
            var featured = upcoming
                ?? publishedMatches.Where(m => m.Slot != null).OrderByDescending(m => m.Slot!.Day).ThenByDescending(m => m.Slot!.StartTime).FirstOrDefault()
                ?? publishedMatches.FirstOrDefault();

            HomeFeaturedMatchVM MapMatch(Match m)
            {
                var isFinal = m.Result?.Status == ResultStatus.Final;
                return new HomeFeaturedMatchVM
                {
                    GroupName = m.Group?.Name ?? "",
                    CourtName = m.Slot?.Court?.Name ?? "Chưa xếp sân",
                    DateString = m.Slot?.Day.ToString("dd/MM/yyyy") ?? "Chưa xếp ngày",
                    TimeString = m.Slot != null ? $"{m.Slot.StartTime:HH\\:mm} - {m.Slot.EndTime:HH\\:mm}" : "Chưa xếp giờ",
                    Status = isFinal ? "Đã kết thúc" : m.Result != null ? "Đang cập nhật" : "Sắp diễn ra",
                    IsFinal = isFinal,
                    TeamAName = m.TeamA?.Name ?? "Đội A",
                    TeamACode = GetTeamCode(m.TeamA),
                    TeamACaptain = m.TeamA?.Athletes.OrderBy(a => a.Id).Select(a => a.FullName).FirstOrDefault()
                                   ?? m.TeamA?.Captain?.FullName ?? "Đội trưởng",
                    TeamBName = m.TeamB?.Name ?? "Đội B",
                    TeamBCode = GetTeamCode(m.TeamB),
                    TeamBCaptain = m.TeamB?.Athletes.OrderBy(a => a.Id).Select(a => a.FullName).FirstOrDefault()
                                   ?? m.TeamB?.Captain?.FullName ?? "Đội trưởng",
                    ScoreA = isFinal ? m.Result!.ScoreA : null,
                    ScoreB = isFinal ? m.Result!.ScoreB : null
                };
            }

            if (featured != null)
            {
                vm.FeaturedMatch = MapMatch(featured);
            }

            var standingsByGroup = new List<(PublicGroupStandingsVM Group, bool HasFinal)>();
            foreach (var groupMatches in matches.GroupBy(m => m.GroupId))
            {
                var group = groupMatches.First().Group;
                var rule = group?.Tournament?.Rule;
                var pointsWin = rule?.PointsWin ?? 3;
                var pointsDraw = rule?.PointsDraw ?? 1;
                var pointsLoss = rule?.PointsLoss ?? 0;
                var rowsByTeam = new Dictionary<long, PublicStandingRowVM>();

                void EnsureTeam(Team? team)
                {
                    if (team == null || rowsByTeam.ContainsKey(team.Id)) return;
                    rowsByTeam[team.Id] = new PublicStandingRowVM
                    {
                        TeamName = team.Name,
                        TeamCode = GetTeamCode(team)
                    };
                }

                foreach (var match in groupMatches)
                {
                    EnsureTeam(match.TeamA);
                    EnsureTeam(match.TeamB);
                    if (match.Result?.Status != ResultStatus.Final || match.TeamA == null || match.TeamB == null) continue;

                    var a = rowsByTeam[match.TeamAId];
                    var b = rowsByTeam[match.TeamBId];
                    a.Played++;
                    b.Played++;
                    a.ScoreFor += match.Result.ScoreA;
                    a.ScoreAgainst += match.Result.ScoreB;
                    b.ScoreFor += match.Result.ScoreB;
                    b.ScoreAgainst += match.Result.ScoreA;

                    if (match.Result.ScoreA > match.Result.ScoreB)
                    {
                        a.Won++;
                        b.Lost++;
                        a.Points += pointsWin;
                        b.Points += pointsLoss;
                    }
                    else if (match.Result.ScoreA < match.Result.ScoreB)
                    {
                        b.Won++;
                        a.Lost++;
                        b.Points += pointsWin;
                        a.Points += pointsLoss;
                    }
                    else
                    {
                        a.Drawn++;
                        b.Drawn++;
                        a.Points += pointsDraw;
                        b.Points += pointsDraw;
                    }
                }

                var sortedRows = rowsByTeam.Values
                    .OrderByDescending(r => r.Points)
                    .ThenByDescending(r => r.Difference)
                    .ThenByDescending(r => r.ScoreFor)
                    .ThenBy(r => r.TeamName)
                    .ToList();
                for (var i = 0; i < sortedRows.Count; i++) sortedRows[i].Rank = i + 1;
                var groupName = group?.Name ?? "Bảng đấu";
                var tournamentName = group?.Tournament?.Name;
                standingsByGroup.Add((new PublicGroupStandingsVM
                {
                    GroupName = string.IsNullOrWhiteSpace(tournamentName) ? groupName : $"{tournamentName} — {groupName}",
                    Rows = sortedRows
                }, groupMatches.Any(m => m.Result?.Status == ResultStatus.Final)));
            }

            vm.PublicStandings = standingsByGroup.OrderBy(g => g.Group.GroupName).Select(g => g.Group).ToList();
            var standingsGroup = standingsByGroup.OrderByDescending(g => g.HasFinal).ThenBy(g => g.Group.GroupName).FirstOrDefault();
            if (standingsGroup.Group != null)
            {
                vm.StandingsGroupName = standingsGroup.Group.GroupName;
                vm.TopStandings = standingsGroup.Group.Rows.Take(5).ToList();
            }

            return View(vm);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not load live data for the home page");
            vm.DatabaseAvailable = false;
            return View(vm);
        }
    }

    private static string GetStatusLabel(TournamentStatus status) => status switch
    {
        TournamentStatus.Preparing => "Đang chuẩn bị",
        TournamentStatus.RegistrationOpen => "Đang mở đăng ký",
        TournamentStatus.TeamsLocked => "Đã khóa đội",
        TournamentStatus.GroupsDrawn => "Đã chia bảng",
        TournamentStatus.SchedulePublished => "Đang diễn ra",
        TournamentStatus.Finished => "Đã kết thúc",
        _ => ""
    };

    private static string GetTeamCode(Team? team) => team == null
        ? "TEAM"
        : team.Name.Length >= 3 ? team.Name[..3].ToUpper() : team.Name.ToUpper();

    public IActionResult Privacy() => View();

    public IActionResult Safety() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
