using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Paintball.Web.Data;
using Paintball.Web.Models.Entities;
using Paintball.Web.Models.Enums;
using Paintball.Web.Models.ViewModels;
using Paintball.Web.Services;

namespace Paintball.Web.Controllers;

[AllowAnonymous]
public class TournamentRequestsController(AppDbContext db) : Controller
{
    [HttpGet]
    public IActionResult Create() => View(new SubmitTournamentRequestVM());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SubmitTournamentRequestVM vm)
    {
        if (vm.RegistrationEnd <= vm.RegistrationStart) ModelState.AddModelError(nameof(vm.RegistrationEnd), "Ngày kết thúc đăng ký phải sau ngày bắt đầu.");
        if (vm.PointsWin <= vm.PointsDraw || vm.PointsDraw < vm.PointsLoss) ModelState.AddModelError(nameof(vm.PointsWin), "Thứ tự điểm cần là thắng > hòa ≥ thua.");
        if (!ModelState.IsValid) return View(vm);
        if (await db.TournamentRequests.AnyAsync(x => x.OrganizerLoginId == vm.OrganizerLoginId && x.Status == TournamentRequestStatus.Pending))
        {
            ModelState.AddModelError(nameof(vm.OrganizerLoginId), "Tên đăng nhập này đã có yêu cầu đang chờ.");
            return View(vm);
        }
        db.TournamentRequests.Add(new TournamentRequest
        {
            OrganizerName = vm.OrganizerName.Trim(), OrganizerEmail = vm.OrganizerEmail.Trim(), OrganizerLoginId = vm.OrganizerLoginId.Trim(),
            TournamentName = vm.TournamentName.Trim(), Description = vm.Description?.Trim(), RegistrationStart = vm.RegistrationStart,
            RegistrationEnd = vm.RegistrationEnd, MaxTeams = vm.MaxTeams,
            GroupCount = TournamentPlanner.Create(vm.MaxTeams).GroupCount,
            PointsWin = vm.PointsWin, PointsDraw = vm.PointsDraw, PointsLoss = vm.PointsLoss,
            CourtName = vm.CourtName.Trim(), Province = vm.Province.Trim(), CourtAddress = vm.CourtAddress.Trim()
        });
        await db.SaveChangesAsync();
        TempData["SuccessMsg"] = "Đã gửi yêu cầu tổ chức giải. Admin sẽ xem xét trước khi tạo tài khoản.";
        return RedirectToAction(nameof(Create));
    }
}
