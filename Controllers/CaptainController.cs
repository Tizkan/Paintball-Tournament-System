using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Data;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Paintball.Web.Models.ViewModels;

namespace Paintball.Web.Controllers;

[Authorize(Roles = "Captain")]
public class CaptainController : Controller
{
    private readonly AppDbContext _db;

    public CaptainController(AppDbContext db)
    {
        _db = db;
    }

    private long GetCurrentUserId()
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return long.TryParse(idClaim, out var id) ? id : 0;
    }

    private IActionResult RedirectFlash(string action, string message, bool isError = false)
    {
        TempData[isError ? "ErrorMsg" : "SuccessMsg"] = message;
        return RedirectToAction(action);
    }

    // 1. Quản lý Đội tuyển của tôi (My Team)
    [HttpGet]
    public async Task<IActionResult> MyTeam()
    {
        var userId = GetCurrentUserId();
        var team = await _db.Teams
            .Include(t => t.Captain)
            .Include(t => t.Athletes)
            .FirstOrDefaultAsync(t => t.CaptainId == userId);

        if (team == null && userId > 0)
        {
            var user = await _db.Users.FindAsync(userId);
            var captainName = user?.FullName ?? User.Identity?.Name ?? "Đội trưởng";
            var contact = user?.PhoneNumber ?? user?.Email ?? "";

            team = new Team
            {
                Name = $"Đội {captainName}",
                Contact = contact,
                CaptainId = userId,
                Athletes = new List<Athlete>
                {
                    new Athlete
                    {
                        FullName = captainName,
                        Contact = contact
                    }
                }
            };

            _db.Teams.Add(team);
            await _db.SaveChangesAsync();

            team = await _db.Teams
                .Include(t => t.Captain)
                .Include(t => t.Athletes)
                .FirstAsync(t => t.Id == team.Id);
        }

        if (team == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var vm = new CaptainDashboardVM
        {
            TeamId = team.Id,
            TeamName = team.Name,
            TeamCode = team.Name.Length >= 3 ? team.Name.Substring(0, 3).ToUpper() : team.Name.ToUpper(),
            CaptainName = team.Athletes.FirstOrDefault()?.FullName ?? team.Captain?.FullName ?? User.Identity?.Name ?? "Đội trưởng",
            Contact = team.Contact,
            Athletes = team.Athletes.Select(a => new AthleteItemVM
            {
                Id = a.Id,
                FullName = a.FullName,
                Contact = a.Contact
            }).ToList()
        };

        return View(vm);
    }

    // Tạo đội tuyển mới
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateTeam(CreateTeamVM vm)
    {
        if (!ModelState.IsValid) return RedirectToAction(nameof(MyTeam));

        var userId = GetCurrentUserId();
        if (userId == 0) return RedirectToAction("Login", "Account");

        var existingTeam = await _db.Teams.FirstOrDefaultAsync(t => t.CaptainId == userId);
        if (existingTeam != null)
            return RedirectFlash(nameof(MyTeam), "Bạn đã có đội tuyển rồi.", isError: true);

        _db.Teams.Add(new Team
        {
            Name = vm.Name.Trim(),
            Contact = vm.Contact?.Trim(),
            CaptainId = userId
        });
        await _db.SaveChangesAsync();

        return RedirectFlash(nameof(MyTeam), "Tạo đội tuyển thành công!");
    }

    // Chỉnh sửa thông tin đội tuyển
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditTeam(EditTeamVM vm)
    {
        if (!ModelState.IsValid)
            return RedirectFlash(nameof(MyTeam), "Thông tin đội tuyển không hợp lệ.", isError: true);

        var userId = GetCurrentUserId();
        var team = await _db.Teams.FirstOrDefaultAsync(t => t.Id == vm.TeamId && t.CaptainId == userId);
        if (team == null)
            return RedirectFlash(nameof(MyTeam), "Không tìm thấy đội tuyển của bạn.", isError: true);

        team.Name = vm.Name.Trim();
        team.Contact = vm.Contact?.Trim();
        await _db.SaveChangesAsync();

        return RedirectFlash(nameof(MyTeam), "Cập nhật thông tin đội tuyển thành công!");
    }

    // Thêm vận động viên vào đội
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAthlete(AddAthleteVM vm)
    {
        if (!ModelState.IsValid) return RedirectToAction(nameof(MyTeam));

        var userId = GetCurrentUserId();
        var team = await _db.Teams.FirstOrDefaultAsync(t => t.Id == vm.TeamId && t.CaptainId == userId);
        if (team == null)
            return RedirectFlash(nameof(MyTeam), "Không tìm thấy đội tuyển của bạn.", isError: true);

        var athlete = new Athlete
        {
            TeamId = team.Id,
            FullName = vm.FullName.Trim(),
            Contact = vm.Contact?.Trim()
        };

        _db.Athletes.Add(athlete);
        await _db.SaveChangesAsync();

        return RedirectFlash(nameof(MyTeam), $"Đã thêm thành viên {athlete.FullName} vào đội tuyển!");
    }

    // Chỉnh sửa thông tin vận động viên
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditAthlete(EditAthleteVM vm)
    {
        if (!ModelState.IsValid)
            return RedirectFlash(nameof(MyTeam), "Thông tin vận động viên không hợp lệ.", isError: true);

        var userId = GetCurrentUserId();
        var athlete = await _db.Athletes
            .Include(a => a.Team).ThenInclude(t => t.Captain)
            .Include(a => a.Team).ThenInclude(t => t.Athletes)
            .FirstOrDefaultAsync(a => a.Id == vm.Id && a.Team.CaptainId == userId);

        if (athlete == null)
            return RedirectFlash(nameof(MyTeam), "Không tìm thấy vận động viên trong đội của bạn.", isError: true);

        athlete.FullName = vm.FullName.Trim();
        athlete.Contact = vm.Contact?.Trim();

        // Nếu là VĐV đầu tiên (Đội trưởng) thì đồng bộ luôn tên đội trưởng đại diện
        var firstAthleteId = athlete.Team.Athletes.OrderBy(a => a.Id).Select(a => a.Id).FirstOrDefault();
        if (athlete.Id == firstAthleteId && athlete.Team.Captain != null)
        {
            athlete.Team.Captain.FullName = athlete.FullName;
        }

        await _db.SaveChangesAsync();
        return RedirectFlash(nameof(MyTeam), $"Đã cập nhật thông tin thành viên {athlete.FullName}!");
    }

    // Xóa vận động viên
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAthlete(long id)
    {
        var userId = GetCurrentUserId();
        var athlete = await _db.Athletes.Include(a => a.Team).FirstOrDefaultAsync(a => a.Id == id && a.Team.CaptainId == userId);
        if (athlete == null)
            return RedirectFlash(nameof(MyTeam), "Không tìm thấy thành viên trong đội của bạn.", isError: true);

        _db.Athletes.Remove(athlete);
        await _db.SaveChangesAsync();
        return RedirectFlash(nameof(MyTeam), "Đã xóa thành viên khỏi đội!");
    }

    // 2. Đăng ký Giải Đấu (Tournaments)
    [HttpGet]
    public async Task<IActionResult> Tournaments()
    {
        var userId = GetCurrentUserId();
        var team = await _db.Teams.FirstOrDefaultAsync(t => t.CaptainId == userId);

        var tourList = new List<CaptainTournamentRegVM>();
        var registeredList = new List<CaptainRegisteredTourVM>();

        try
        {
            if (_db.Database.CanConnect())
            {
                var now = DateTime.Now;
                var allTours = await _db.Tournaments.ToListAsync();
                var teamRegs = team != null 
                    ? await _db.Registrations.Where(r => r.TeamId == team.Id).ToListAsync() 
                    : new List<Registration>();

                foreach (var t in allTours)
                {
                    var userReg = teamRegs.FirstOrDefault(r => r.TournamentId == t.Id);
                    tourList.Add(new CaptainTournamentRegVM
                    {
                        TournamentId = t.Id,
                        TournamentName = t.Name,
                        Format = t.Format,
                        RegistrationStart = t.RegistrationStart,
                        RegistrationEnd = t.RegistrationEnd,
                        MaxTeams = t.MaxTeams,
                        RegisteredCount = _db.Registrations.Count(r => r.TournamentId == t.Id),
                        IsRegistered = userReg != null,
                        RegStatus = userReg?.Status.ToString()
                    });

                    if (userReg != null)
                    {
                        registeredList.Add(new CaptainRegisteredTourVM
                        {
                            RegistrationId = userReg.Id,
                            TournamentId = t.Id,
                            TournamentName = t.Name,
                            Status = userReg.Status.ToString(),
                            SubmittedAt = userReg.SubmittedAt,
                            RejectReason = userReg.RejectReason
                        });
                    }
                }
            }
        }
        catch { }

        ViewBag.RegisteredList = registeredList;
        ViewBag.HasTeam = team != null;
        return View(tourList);
    }

    // Đăng ký tham gia một giải đấu
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegisterTournament(long tournamentId)
    {
        var userId = GetCurrentUserId();
        var team = await _db.Teams.FirstOrDefaultAsync(t => t.CaptainId == userId);
        if (team == null)
        {
            TempData["ErrorMsg"] = "Bạn cần tạo đội tuyển trước khi đăng ký tham gia giải đấu.";
            return RedirectToAction(nameof(MyTeam));
        }

        var tour = await _db.Tournaments.FindAsync(tournamentId);
        if (tour == null)
        {
            TempData["ErrorMsg"] = "Giải đấu không tồn tại.";
            return RedirectToAction(nameof(Tournaments));
        }

        var isAlready = await _db.Registrations.AnyAsync(r => r.TournamentId == tour.Id && r.TeamId == team.Id);
        if (isAlready)
        {
            TempData["ErrorMsg"] = "Đội của bạn đã đăng ký giải đấu này rồi.";
            return RedirectToAction(nameof(Tournaments));
        }

        if (tour.Status != TournamentStatus.RegistrationOpen || DateTime.Now > tour.RegistrationEnd)
        {
            TempData["ErrorMsg"] = "Giải đấu đã đóng đăng ký hoặc đã kết thúc.";
            return RedirectToAction(nameof(Tournaments));
        }

        var reg = new Registration
        {
            TournamentId = tour.Id,
            TeamId = team.Id,
            Status = RegistrationStatus.Pending,
            SubmittedAt = DateTime.Now
        };

        _db.Registrations.Add(reg);
        await _db.SaveChangesAsync();

        TempData["SuccessMsg"] = "Nộp đơn đăng ký giải đấu thành công! Vui lòng chờ Ban tổ chức phê duyệt.";
        return RedirectToAction(nameof(Tournaments));
    }

    // 3. Lịch đấu của đội tôi (My Matches)
    [HttpGet]
    public async Task<IActionResult> MyMatches()
    {
        var userId = GetCurrentUserId();
        var team = await _db.Teams.FirstOrDefaultAsync(t => t.CaptainId == userId);

        var matches = new List<PublicScheduleVM>();

        try
        {
            if (_db.Database.CanConnect() && team != null)
            {
                var matchEntities = await _db.Matches
                    .Include(m => m.Group)
                    .Include(m => m.TeamA).ThenInclude(t => t.Captain)
                    .Include(m => m.TeamB).ThenInclude(t => t.Captain)
                    .Include(m => m.Slot).ThenInclude(s => s!.Court)
                    .Include(m => m.Result)
                    .Where(m => m.TeamAId == team.Id || m.TeamBId == team.Id)
                    .ToListAsync();

                matches = matchEntities.Select(m => new PublicScheduleVM
                {
                    GroupName = m.Group != null ? m.Group.Name : "Bảng đấu",
                    CourtName = m.Slot != null && m.Slot.Court != null ? m.Slot.Court.Name : "Chưa xếp sân",
                    TimeSlotString = m.Slot != null ? $"{m.Slot.StartTime:HH\\:mm} - {m.Slot.EndTime:HH\\:mm}" : "Chưa xếp giờ",
                    DateString = m.Slot != null ? m.Slot.Day.ToString("dd/MM/yyyy") : "Chưa xếp ngày",
                    TeamAName = m.TeamA != null ? m.TeamA.Name : "Đội A",
                    TeamACode = m.TeamA != null && m.TeamA.Name.Length >= 3 ? m.TeamA.Name.Substring(0, 3).ToUpper() : "TMA",
                    TeamACaptain = m.TeamA != null && m.TeamA.Captain != null ? m.TeamA.Captain.FullName : "Đội trưởng",
                    TeamBName = m.TeamB != null ? m.TeamB.Name : "Đội B",
                    TeamBCode = m.TeamB != null && m.TeamB.Name.Length >= 3 ? m.TeamB.Name.Substring(0, 3).ToUpper() : "TMB",
                    TeamBCaptain = m.TeamB != null && m.TeamB.Captain != null ? m.TeamB.Captain.FullName : "Đội trưởng",
                    ScoreA = m.Result != null ? m.Result.ScoreA : null,
                    ScoreB = m.Result != null ? m.Result.ScoreB : null,
                    Status = m.Result != null ? (m.Result.Status == ResultStatus.Final ? "Đã kết thúc" : "Đang cập nhật") : "Sắp diễn ra"
                }).ToList();
            }
        }
        catch { }

        return View(matches);
    }
}
