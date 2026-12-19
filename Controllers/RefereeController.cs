using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Data;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Paintball.Web.Models.ViewModels;

namespace Paintball.Web.Controllers;

[Authorize(Roles = "Referee")]
public class RefereeController : Controller
{
    private readonly AppDbContext _db;
    private readonly ILogger<RefereeController> _logger;

    public RefereeController(AppDbContext db, ILogger<RefereeController> logger)
    {
        _db = db;
        _logger = logger;
    }

    private long GetCurrentUserId()
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return long.TryParse(idClaim, out var id) ? id : 0;
    }

    private IQueryable<Match> MatchDetailsQuery() => _db.Matches
        .Include(m => m.Group)
        .Include(m => m.TeamA).ThenInclude(t => t.Captain)
        .Include(m => m.TeamB).ThenInclude(t => t.Captain)
        .Include(m => m.Slot).ThenInclude(s => s!.Court)
        .Include(m => m.Result);

    private static void PopulateMatchDetails(EnterScoreVM vm, Match match)
    {
        vm.TeamAName = match.TeamA.Name;
        vm.TeamACode = match.TeamA.Name.Length >= 3 ? match.TeamA.Name[..3].ToUpper() : match.TeamA.Name.ToUpper();
        vm.TeamBName = match.TeamB.Name;
        vm.TeamBCode = match.TeamB.Name.Length >= 3 ? match.TeamB.Name[..3].ToUpper() : match.TeamB.Name.ToUpper();
        vm.GroupName = match.Group?.Name ?? "Bảng đấu";
        vm.CourtName = match.Slot?.Court?.Name ?? "Chưa xếp sân";
        vm.TimeSlotString = match.Slot != null
            ? $"{match.Slot.StartTime:HH\\:mm} - {match.Slot.EndTime:HH\\:mm}"
            : "Chưa xếp giờ";
        vm.ScoreA = match.Result?.ScoreA ?? vm.ScoreA;
        vm.ScoreB = match.Result?.ScoreB ?? vm.ScoreB;
        vm.IsFinal = match.Result?.Status == ResultStatus.Final;
        vm.IsPendingApproval = match.Result?.Status == ResultStatus.PendingApproval;
    }

    [HttpGet]
    public async Task<IActionResult> MyMatches()
    {
        var userId = GetCurrentUserId();
        if (userId <= 0) return Forbid();

        try
        {
            var matches = await MatchDetailsQuery()
                .Where(m => m.MainRefereeId == userId)
                .OrderBy(m => m.Slot == null)
                .ThenBy(m => m.Slot!.Day).ThenBy(m => m.Slot!.StartTime).ThenBy(m => m.Id)
                .ToListAsync();

            var viewModels = matches.Select(m => new RefereeMatchVM
            {
                MatchId = m.Id,
                GroupName = m.Group?.Name ?? "Bảng đấu",
                CourtName = m.Slot?.Court?.Name ?? "Chưa xếp sân",
                TimeSlotString = m.Slot != null ? $"{m.Slot.StartTime:HH\\:mm} - {m.Slot.EndTime:HH\\:mm}" : "Chưa xếp giờ",
                DateString = m.Slot?.Day.ToString("dd/MM/yyyy") ?? "Chưa xếp ngày",
                TeamAName = m.TeamA?.Name ?? "Đội A",
                TeamACode = m.TeamA != null && m.TeamA.Name.Length >= 3 ? m.TeamA.Name[..3].ToUpper() : "TMA",
                TeamACaptain = m.TeamA?.Captain?.FullName ?? "Đội trưởng",
                TeamBName = m.TeamB?.Name ?? "Đội B",
                TeamBCode = m.TeamB != null && m.TeamB.Name.Length >= 3 ? m.TeamB.Name[..3].ToUpper() : "TMB",
                TeamBCaptain = m.TeamB?.Captain?.FullName ?? "Đội trưởng",
                ScoreA = m.Result?.ScoreA,
                ScoreB = m.Result?.ScoreB,
                IsFinal = m.Result?.Status == ResultStatus.Final,
                IsPendingApproval = m.Result?.Status == ResultStatus.PendingApproval,
                ResultStatus = m.Result == null ? "Chưa nhập điểm"
                    : m.Result.Status == ResultStatus.Final ? "Đã duyệt / công bố"
                    : m.Result.Status == ResultStatus.PendingApproval ? "Chờ BTC giải duyệt" : "Bản nháp"
            }).ToList();

            return View(viewModels);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not load assigned matches for referee {RefereeId}", userId);
            TempData["ErrorMsg"] = "Không tải được danh sách trận được phân công.";
            return View(new List<RefereeMatchVM>());
        }
    }

    [HttpGet]
    public async Task<IActionResult> EnterScore(long id)
    {
        var userId = GetCurrentUserId();
        if (userId <= 0) return Forbid();

        try
        {
            var match = await MatchDetailsQuery().FirstOrDefaultAsync(m => m.Id == id);
            if (match == null)
            {
                TempData["ErrorMsg"] = $"Không tìm thấy trận #{id} trong cơ sở dữ liệu.";
                return RedirectToAction(nameof(MyMatches));
            }
            if (match.MainRefereeId != userId)
            {
                _logger.LogWarning("Referee {CurrentRefereeId} tried to open match {MatchId}, assigned referee is {AssignedRefereeId}", userId, id, match.MainRefereeId);
                TempData["ErrorMsg"] = $"Không thể mở trận #{id}: tài khoản đang đăng nhập có ID {userId}, nhưng trận đang lưu trọng tài ID {match.MainRefereeId?.ToString() ?? "chưa phân công"}.";
                return RedirectToAction(nameof(MyMatches));
            }

            var vm = new EnterScoreVM { MatchId = match.Id };
            PopulateMatchDetails(vm, match);
            return View(vm);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not open score entry for match {MatchId}", id);
            TempData["ErrorMsg"] = "Không tải được biên bản trận đấu.";
            return RedirectToAction(nameof(MyMatches));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EnterScore(EnterScoreVM vm)
    {
        var userId = GetCurrentUserId();
        if (userId <= 0) return Forbid();

        try
        {
            var match = await MatchDetailsQuery().FirstOrDefaultAsync(m => m.Id == vm.MatchId);
            if (match == null)
            {
                TempData["ErrorMsg"] = $"Không thể lưu điểm: không tìm thấy trận #{vm.MatchId}.";
                return RedirectToAction(nameof(MyMatches));
            }
            if (match.MainRefereeId != userId)
            {
                _logger.LogWarning("Referee {CurrentRefereeId} tried to save match {MatchId}, assigned referee is {AssignedRefereeId}", userId, vm.MatchId, match.MainRefereeId);
                TempData["ErrorMsg"] = $"Không thể lưu trận #{vm.MatchId}: tài khoản đang đăng nhập có ID {userId}, nhưng trận đang lưu trọng tài ID {match.MainRefereeId?.ToString() ?? "chưa phân công"}.";
                return RedirectToAction(nameof(MyMatches));
            }
            if (match.Result?.Status == ResultStatus.Final)
            {
                TempData["ErrorMsg"] = "Biên bản đã khóa; không thể sửa kết quả.";
                return RedirectToAction(nameof(MyMatches));
            }
            if (match.Result?.Status == ResultStatus.PendingApproval)
            {
                TempData["ErrorMsg"] = "Kết quả đang chờ BTC giải duyệt. Bạn chỉ có thể sửa sau khi BTC trả kết quả về.";
                return RedirectToAction(nameof(MyMatches));
            }

            if (!ModelState.IsValid)
            {
                PopulateMatchDetails(vm, match);
                return View(vm);
            }

            match.Result ??= new MatchResult { MatchId = match.Id };
            match.Result.ScoreA = vm.ScoreA;
            match.Result.ScoreB = vm.ScoreB;
            match.Result.EnteredBy = userId;
            match.Result.EnteredAt = DateTime.Now;
            match.Result.Status = vm.SubmitForApproval ? ResultStatus.PendingApproval : ResultStatus.Draft;

            await _db.SaveChangesAsync();
            TempData["SuccessMsg"] = vm.SubmitForApproval
                ? "Đã gửi kết quả cho BTC giải duyệt. Điểm sẽ được công bố sau khi BTC phê duyệt."
                : "Đã lưu bản nháp kết quả. Trận chưa được gửi duyệt và chưa tính vào bảng xếp hạng.";
            return RedirectToAction(nameof(MyMatches));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not save score for match {MatchId} by referee {RefereeId}", vm.MatchId, userId);
            TempData["ErrorMsg"] = $"Không lưu được kết quả. Chi tiết: {ex.GetBaseException().Message}";
            return RedirectToAction(nameof(MyMatches));
        }
    }
}
