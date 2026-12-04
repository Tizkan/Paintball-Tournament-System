using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Data;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Paintball.Web.Models.ViewModels;
using Paintball.Web.Services;

namespace Paintball.Web.Controllers;

[Authorize(Roles = "Organizer")]
public class OrganizerController(AppDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var tournament = await MyTournamentAsync();
        if (tournament == null) return NotFound();
        var rankingRows = await db.Rankings
            .Where(r => r.Group.TournamentId == tournament.Id)
            .Select(r => new { r.GroupId, TeamName = r.Team.Name })
            .ToListAsync();
        ViewBag.GroupTeams = rankingRows
            .GroupBy(r => r.GroupId)
            .ToDictionary(g => g.Key, g => g.Select(x => x.TeamName).OrderBy(name => name).ToList());
        return View(tournament);
    }

    [HttpGet]
    public async Task<IActionResult> Teams()
    {
        var tournament = await MyTournamentAsync();
        if (tournament == null) return NotFound();
        ViewBag.Registrations = await db.Registrations.Include(r => r.Team).ThenInclude(t => t.Athletes)
            .Where(r => r.TournamentId == tournament.Id).OrderByDescending(r => r.SubmittedAt).ToListAsync();
        var teamGroups = await db.Rankings
            .Where(r => r.Group.TournamentId == tournament.Id)
            .Select(r => new { r.TeamId, GroupName = r.Group.Name })
            .ToListAsync();
        ViewBag.TeamGroups = teamGroups
            .GroupBy(x => x.TeamId)
            .ToDictionary(g => g.Key, g => g.First().GroupName);
        return View(tournament);
    }

    [HttpGet]
    public async Task<IActionResult> TeamDetails(long id)
    {
        var tid = await TournamentIdAsync();
        var registration = await db.Registrations
            .Include(r => r.Tournament).Include(r => r.Team).ThenInclude(t => t.Athletes)
            .FirstOrDefaultAsync(r => r.Id == id && r.TournamentId == tid);
        return registration == null ? NotFound() : View(registration);
    }

    [HttpGet]
    public async Task<IActionResult> Referees()
    {
        var tournament = await MyTournamentAsync();
        if (tournament == null) return NotFound();
        ViewBag.Referees = await db.Users.Where(u => u.TournamentId == tournament.Id && u.Role == Role.Referee)
            .OrderBy(u => u.FullName).ToListAsync();
        ViewBag.Matches = await db.Matches.Include(m => m.Group).Include(m => m.TeamA).Include(m => m.TeamB).Include(m => m.MainReferee)
            .Include(m => m.Slot).ThenInclude(s => s!.Court)
            .Where(m => m.Group.TournamentId == tournament.Id).OrderBy(m => m.Group.Name).ThenBy(m => m.Id).ToListAsync();
        return View(tournament);
    }

    [HttpGet]
    public async Task<IActionResult> Matches()
    {
        var tournament = await MyTournamentAsync();
        if (tournament == null) return NotFound();
        ViewBag.Matches = await db.Matches.Include(m => m.Group).Include(m => m.TeamA).Include(m => m.TeamB)
            .Include(m => m.MainReferee).Include(m => m.Result).Include(m => m.Slot).ThenInclude(s => s!.Court)
            .Where(m => m.Group.TournamentId == tournament.Id).OrderBy(m => m.Group.Name).ThenBy(m => m.Id).ToListAsync();
        ViewBag.Referees = await db.Users.Where(u => u.TournamentId == tournament.Id && u.Role == Role.Referee && u.Status == AccountStatus.Active)
            .OrderBy(u => u.FullName).ToListAsync();
        ViewBag.Courts = await db.Courts.Where(c => c.TournamentId == tournament.Id && c.Available).OrderBy(c => c.Name).ToListAsync();
        return View(tournament);
    }

    [HttpGet]
    public async Task<IActionResult> Courts()
    {
        var tournament = await MyTournamentAsync();
        if (tournament == null) return NotFound();
        ViewBag.AllCourts = await db.Courts.Include(c => c.Tournament).OrderBy(c => c.Name).ToListAsync();
        return View(tournament);
    }

    private IActionResult RedirectFlash(string action, string message, bool isError = false, object? routeValues = null)
    {
        TempData[isError ? "ErrorMsg" : "SuccessMsg"] = message;
        return RedirectToAction(action, routeValues);
    }

    private static bool IsValidNameAndContact(string name, string? contact) =>
        !string.IsNullOrWhiteSpace(name) && name.Trim().Length <= 100 && (contact?.Length ?? 0) <= 200;

    private Task<Tournament?> MyTournamentAsync()
    {
        var userId = long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return db.Tournaments.Include(t => t.Courts).Include(t => t.Groups)
            .FirstOrDefaultAsync(t => t.OrganizerUserId == userId);
    }

    private Task<long> TournamentIdAsync()
    {
        var userId = long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return db.Tournaments.Where(t => t.OrganizerUserId == userId).Select(t => t.Id).FirstAsync();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DecideRegistration(long id, bool approve)
    {
        var tid = await TournamentIdAsync();
        var reg = await db.Registrations.Include(r => r.Tournament).Include(r => r.Team)
            .FirstOrDefaultAsync(r => r.Id == id && r.TournamentId == tid);
        if (reg == null) return NotFound();
        if (!approve)
        {
            reg.Status = RegistrationStatus.Rejected;
            await db.SaveChangesAsync();
            return RedirectToAction(nameof(Teams));
        }

        if (reg.Status == RegistrationStatus.Approved) return RedirectToAction(nameof(Teams));
        var approvedCount = await db.Registrations.CountAsync(r => r.TournamentId == tid && r.Status == RegistrationStatus.Approved);
        if (approvedCount >= reg.Tournament.MaxTeams)
        {
            TempData["ErrorMsg"] = $"Giải đã đủ {reg.Tournament.MaxTeams} đội, không thể duyệt thêm.";
            return RedirectToAction(nameof(Teams));
        }

        await using var transaction = await db.Database.BeginTransactionAsync();
        var groups = await db.Groups.Where(g => g.TournamentId == tid).OrderBy(g => g.Id).ToListAsync();
        if (groups.Count == 0)
        {
            var groupCount = reg.Tournament.GroupCount > 0 ? reg.Tournament.GroupCount : TournamentPlanner.Create(reg.Tournament.MaxTeams).GroupCount;
            groups = Enumerable.Range(0, groupCount)
                .Select(i => new TournamentGroup { TournamentId = tid, Name = $"Bảng {(char)('A' + i)}" }).ToList();
            db.Groups.AddRange(groups);
            await db.SaveChangesAsync();
        }

        var groupLoads = await db.Rankings.Where(r => groups.Select(g => g.Id).Contains(r.GroupId))
            .GroupBy(r => r.GroupId).Select(g => new { GroupId = g.Key, Count = g.Count() }).ToListAsync();
        var minLoad = groups.Min(g => groupLoads.FirstOrDefault(x => x.GroupId == g.Id)?.Count ?? 0);
        var leastLoaded = groups.Where(g => (groupLoads.FirstOrDefault(x => x.GroupId == g.Id)?.Count ?? 0) == minLoad).ToList();
        var targetGroup = leastLoaded[Random.Shared.Next(leastLoaded.Count)];
        var opponents = await db.Rankings.Where(r => r.GroupId == targetGroup.Id).Select(r => r.TeamId).ToListAsync();

        reg.Status = RegistrationStatus.Approved;
        db.Rankings.Add(new RankingEntry { GroupId = targetGroup.Id, TeamId = reg.TeamId, Provisional = true });
        foreach (var opponentId in opponents)
            db.Matches.Add(new Match { GroupId = targetGroup.Id, TeamAId = opponentId, TeamBId = reg.TeamId });
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["SuccessMsg"] = $"Đã duyệt đội {reg.Team.Name} và bốc vào {targetGroup.Name}; lịch vòng bảng được cập nhật.";
        return RedirectToAction(nameof(Teams));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAthlete(long id)
    {
        var tid = await TournamentIdAsync();
        var athlete = await db.Athletes.Include(a => a.Team).FirstOrDefaultAsync(a => a.Id == id && db.Registrations.Any(r => r.TeamId == a.TeamId && r.TournamentId == tid));
        if (athlete == null) return NotFound();
        var registrationId = await db.Registrations.Where(r => r.TournamentId == tid && r.TeamId == athlete.TeamId).Select(r => r.Id).FirstAsync();
        db.Athletes.Remove(athlete);
        await db.SaveChangesAsync();
        TempData["SuccessMsg"] = $"Đã xóa thành viên {athlete.FullName}.";
        return RedirectToAction(nameof(TeamDetails), new { id = registrationId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateTeam(long registrationId, string name, string? contact)
    {
        var tid = await TournamentIdAsync();
        var registration = await db.Registrations.Include(r => r.Team)
            .FirstOrDefaultAsync(r => r.Id == registrationId && r.TournamentId == tid);
        if (registration == null) return NotFound();
        if (!IsValidNameAndContact(name, contact))
            return RedirectFlash(nameof(TeamDetails), "Tên đội hoặc thông tin liên hệ không hợp lệ.", isError: true, new { id = registration.Id });

        registration.Team.Name = name.Trim();
        registration.Team.Contact = string.IsNullOrWhiteSpace(contact) ? null : contact.Trim();
        await db.SaveChangesAsync();
        return RedirectFlash(nameof(TeamDetails), "Đã cập nhật thông tin đội.", routeValues: new { id = registration.Id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAthlete(long registrationId, string fullName, string? contact)
    {
        var tid = await TournamentIdAsync();
        var registration = await db.Registrations.FirstOrDefaultAsync(r => r.Id == registrationId && r.TournamentId == tid);
        if (registration == null) return NotFound();
        if (!IsValidNameAndContact(fullName, contact))
            return RedirectFlash(nameof(TeamDetails), "Tên thành viên hoặc thông tin liên hệ không hợp lệ.", isError: true, new { id = registration.Id });

        db.Athletes.Add(new Athlete { TeamId = registration.TeamId, FullName = fullName.Trim(), Contact = string.IsNullOrWhiteSpace(contact) ? null : contact.Trim() });
        await db.SaveChangesAsync();
        return RedirectFlash(nameof(TeamDetails), $"Đã thêm thành viên {fullName.Trim()}.", routeValues: new { id = registration.Id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateAthlete(long id, string fullName, string? contact)
    {
        var tid = await TournamentIdAsync();
        var athlete = await db.Athletes.FirstOrDefaultAsync(a => a.Id == id &&
            db.Registrations.Any(r => r.TeamId == a.TeamId && r.TournamentId == tid));
        if (athlete == null) return NotFound();
        var registrationId = await db.Registrations.Where(r => r.TournamentId == tid && r.TeamId == athlete.TeamId).Select(r => r.Id).FirstAsync();
        if (!IsValidNameAndContact(fullName, contact))
            return RedirectFlash(nameof(TeamDetails), "Tên thành viên hoặc thông tin liên hệ không hợp lệ.", isError: true, new { id = registrationId });

        athlete.FullName = fullName.Trim();
        athlete.Contact = string.IsNullOrWhiteSpace(contact) ? null : contact.Trim();
        await db.SaveChangesAsync();
        return RedirectFlash(nameof(TeamDetails), $"Đã cập nhật thông tin thành viên {athlete.FullName}.", routeValues: new { id = registrationId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteTeam(long registrationId)
    {
        var tid = await TournamentIdAsync();
        var registration = await db.Registrations.Include(r => r.Team).FirstOrDefaultAsync(r => r.Id == registrationId && r.TournamentId == tid);
        if (registration == null) return NotFound();
        var teamId = registration.TeamId;
        if (await db.Matches.AnyAsync(m => m.TeamAId == teamId || m.TeamBId == teamId))
        {
            TempData["ErrorMsg"] = "Không thể gỡ đội đã có trận đấu trong lịch vòng bảng.";
            return RedirectToAction(nameof(TeamDetails), new { id = registrationId });
        }
        db.Registrations.Remove(registration);
        if (!await db.Registrations.AnyAsync(r => r.TeamId == teamId && r.Id != registrationId))
        {
            var team = await db.Teams.Include(t => t.Athletes).FirstAsync(t => t.Id == teamId);
            db.Athletes.RemoveRange(team.Athletes); db.Teams.Remove(team);
        }
        await db.SaveChangesAsync();
        TempData["SuccessMsg"] = $"Đã gỡ đội {registration.Team.Name} khỏi giải.";
        return RedirectToAction(nameof(Teams));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignReferee(long matchId, long? refereeId)
    {
        var tid = await TournamentIdAsync();
        var match = await db.Matches.Include(m => m.Group).FirstOrDefaultAsync(m => m.Id == matchId && m.Group.TournamentId == tid);
        if (match == null) return NotFound();
        if (refereeId.HasValue && !await db.Users.AnyAsync(u => u.Id == refereeId && u.TournamentId == tid && u.Role == Role.Referee && u.Status == AccountStatus.Active))
        {
            TempData["ErrorMsg"] = "Trọng tài đã chọn không hợp lệ hoặc đang bị khóa.";
            return RedirectToAction(nameof(Referees));
        }

        match.MainRefereeId = refereeId;
        if (!refereeId.HasValue && match.Published)
        {
            match.Published = false;
        }
        try
        {
            await db.SaveChangesAsync();
            TempData["SuccessMsg"] = refereeId.HasValue
                ? "Đã lưu phân công trọng tài cho trận đấu."
                : "Đã gỡ trọng tài và chuyển trận đấu về trạng thái nháp.";
        }
        catch (DbUpdateException)
        {
            TempData["ErrorMsg"] = "Không thể cập nhật phân công trọng tài cho trận đấu này.";
        }
        return RedirectToAction(nameof(Referees));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateMatchSchedule(EditScheduleTimeVM vm)
    {
        var tid = await TournamentIdAsync();
        var match = await db.Matches.Include(m => m.Group).Include(m => m.Slot).Include(m => m.Result)
            .FirstOrDefaultAsync(m => m.Id == vm.Id && m.Group.TournamentId == tid);
        if (match == null) return NotFound();
        if (match.Result?.Status == ResultStatus.Final)
            return RedirectFlash(nameof(Matches), "Không thể sửa lịch trận đã chốt kết quả.", isError: true);
        if (match.Published)
            return RedirectFlash(nameof(Matches), "Trận đấu này đã được công bố lịch.", isError: true);

        if (vm.EndTime <= vm.StartTime || !vm.CourtId.HasValue)
            return RedirectFlash(nameof(Matches), "Vui lòng chọn sân và nhập giờ kết thúc sau giờ bắt đầu.", isError: true);

        var court = await db.Courts.FirstOrDefaultAsync(c => c.Id == vm.CourtId && c.TournamentId == tid && c.Available);
        if (court == null)
        {
            TempData["ErrorMsg"] = "Sân đã chọn không thuộc giải hoặc đang tạm ngưng hoạt động.";
            return RedirectToAction(nameof(Matches));
        }

        if (vm.MainRefereeId.HasValue)
        {
            var validReferee = await db.Users.AnyAsync(u => u.Id == vm.MainRefereeId.Value && u.TournamentId == tid && u.Role == Role.Referee && u.Status == AccountStatus.Active);
            if (!validReferee)
            {
                TempData["ErrorMsg"] = "Trọng tài đã chọn không hợp lệ hoặc chưa thuộc giải đấu này.";
                return RedirectToAction(nameof(Matches));
            }
            match.MainRefereeId = vm.MainRefereeId.Value;
        }
        else if (Request.Form.ContainsKey(nameof(vm.MainRefereeId)))
        {
            match.MainRefereeId = null;
        }

        var candidate = new TimeSlot { TournamentId = tid, CourtId = court.Id, Day = vm.Day, StartTime = vm.StartTime, EndTime = vm.EndTime };
        long currentSlotId = match.SlotId ?? 0L;
        var courtSlots = await db.TimeSlots.Where(s => s.CourtId == court.Id && s.Day == vm.Day && s.Id != currentSlotId).ToListAsync();
        if (courtSlots.Any(s => s.Overlaps(candidate)))
        {
            TempData["ErrorMsg"] = $"Sân {court.Name} đã có lịch trùng khung giờ {vm.StartTime:HH\\:mm} - {vm.EndTime:HH\\:mm}.";
            return RedirectToAction(nameof(Matches));
        }

        var teamMatches = await db.Matches.Include(m => m.Slot)
            .Where(m => m.Group.TournamentId == tid && m.Id != match.Id && m.Slot != null && m.Slot.Day == vm.Day &&
                (m.TeamAId == match.TeamAId || m.TeamBId == match.TeamAId || m.TeamAId == match.TeamBId || m.TeamBId == match.TeamBId))
            .ToListAsync();
        if (teamMatches.Any(m => m.Slot!.Overlaps(candidate)))
        {
            TempData["ErrorMsg"] = "Một trong hai đội đã có trận khác trùng khung giờ.";
            return RedirectToAction(nameof(Matches));
        }

        try
        {
            if (match.Slot == null)
            {
                db.TimeSlots.Add(candidate);
                await db.SaveChangesAsync();
                match.SlotId = candidate.Id;
                match.Slot = candidate;
            }
            else
            {
                match.Slot.CourtId = court.Id;
                match.Slot.Day = vm.Day;
                match.Slot.StartTime = vm.StartTime;
                match.Slot.EndTime = vm.EndTime;
            }

            // Đảm bảo không vi phạm CK_Matches_Published: chỉ công bố khi đã có đủ SlotId và MainRefereeId
            if (vm.Published && !match.MainRefereeId.HasValue)
            {
                match.Published = false;
                await db.SaveChangesAsync();
                TempData["SuccessMsg"] = "Đã lưu sân & khung giờ! Hãy phân công trọng tài chính để công bố trận đấu.";
                return RedirectToAction(nameof(Matches));
            }

            match.Published = vm.Published && match.SlotId.HasValue && match.MainRefereeId.HasValue;
            await db.SaveChangesAsync();
            TempData["SuccessMsg"] = match.Published
                ? "Đã cập nhật lịch, trọng tài và công bố trận đấu!"
                : "Đã lưu thông tin lịch thi đấu (trạng thái nháp).";
        }
        catch (DbUpdateException)
        {
            TempData["ErrorMsg"] = "Không thể lưu lịch thi đấu do ràng buộc dữ liệu. Vui lòng kiểm tra sân, khung giờ và trọng tài chính.";
        }

        return RedirectToAction(nameof(Matches));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult UpdateCourt() => Forbid();

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult SaveScore(long matchId, int scoreA, int scoreB) => Forbid();

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> ApproveResult(long matchId) =>
        UpdateResultStatusAsync(matchId, ResultStatus.Final, "Đã duyệt và công bố kết quả trận đấu.");

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> ReturnResultToReferee(long matchId) =>
        UpdateResultStatusAsync(matchId, ResultStatus.Draft, "Đã trả kết quả về trọng tài để kiểm tra và gửi lại.");

    private async Task<IActionResult> UpdateResultStatusAsync(long matchId, ResultStatus status, string message)
    {
        var tid = await TournamentIdAsync();
        var match = await db.Matches.Include(m => m.Group).Include(m => m.Result)
            .FirstOrDefaultAsync(m => m.Id == matchId && m.Group.TournamentId == tid);
        if (match?.Result == null || match.Result.Status != ResultStatus.PendingApproval) return NotFound();
        match.Result.Status = status;
        await db.SaveChangesAsync();
        return RedirectFlash(nameof(Matches), message);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReferee(string fullName, string loginId, string password, string? email)
    {
        var tid = await TournamentIdAsync();
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(loginId) || string.IsNullOrWhiteSpace(password) || password.Length < 8)
        {
            TempData["ErrorMsg"] = "Vui lòng nhập đầy đủ họ tên, tên đăng nhập và mật khẩu tối thiểu 8 ký tự.";
            return RedirectToAction(nameof(Referees));
        }

        var normalizedLogin = loginId.Trim();
        if (await db.Users.AnyAsync(u => u.LoginId == normalizedLogin))
        {
            TempData["ErrorMsg"] = $"Tên đăng nhập '{normalizedLogin}' đã tồn tại.";
            return RedirectToAction(nameof(Referees));
        }

        var user = new UserAccount
        {
            FullName = fullName.Trim(),
            LoginId = normalizedLogin,
            Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim(),
            Role = Role.Referee,
            TournamentId = tid
        };
        user.PasswordHash = new PasswordHasher<UserAccount>().HashPassword(user, password);
        db.Users.Add(user);
        await db.SaveChangesAsync();
        TempData["SuccessMsg"] = $"Đã tạo tài khoản trọng tài {user.FullName} ({user.LoginId}).";
        return RedirectToAction(nameof(Referees));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteReferee(long id)
    {
        var tid = await TournamentIdAsync();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == id && u.TournamentId == tid && u.Role == Role.Referee);
        if (user == null)
        {
            TempData["ErrorMsg"] = "Không tìm thấy tài khoản trọng tài này.";
            return RedirectToAction(nameof(Referees));
        }

        if (await db.Matches.Include(m => m.Group).AnyAsync(m => m.MainRefereeId == id && m.Group.TournamentId == tid))
        {
            TempData["ErrorMsg"] = $"Trọng tài {user.FullName} đang được phân công trận đấu. Hãy gỡ phân công trước khi xóa.";
            return RedirectToAction(nameof(Referees));
        }

        var tournament = await db.Tournaments.FirstOrDefaultAsync(t => t.Id == tid);
        if (tournament?.RefereeUserId == id) tournament.RefereeUserId = null;
        db.Users.Remove(user);
        await db.SaveChangesAsync();
        TempData["SuccessMsg"] = $"Đã xóa trọng tài {user.FullName}.";
        return RedirectToAction(nameof(Referees));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Finish()
    {
        var userId = long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var tournament = await db.Tournaments.FirstOrDefaultAsync(t => t.OrganizerUserId == userId && t.Status != TournamentStatus.Finished);
        if (tournament == null) return NotFound();
        tournament.Status = TournamentStatus.Finished;
        foreach (var account in await db.Users.Where(u => u.TournamentId == tournament.Id && (u.Role == Role.Organizer || u.Role == Role.Referee)).ToListAsync()) account.Status = AccountStatus.Locked;
        await db.SaveChangesAsync();
        await HttpContext.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }
}
