using System.ComponentModel.DataAnnotations;
using Paintball.Web.Models.Enums;

namespace Paintball.Web.Models.Entities;

public class UserAccount
{
    public long Id { get; set; }
    [Required, MaxLength(100)] public string FullName { get; set; } = "";
    [Required, MaxLength(50)] public string LoginId { get; set; } = "";
    [Required] public string PasswordHash { get; set; } = "";
    public bool MustChangePassword { get; set; }
    [MaxLength(200)] public string? Email { get; set; }
    [MaxLength(20)]  public string? PhoneNumber { get; set; }
    public Role Role { get; set; }
    public AccountStatus Status { get; set; } = AccountStatus.Active;
    public long? TournamentId { get; set; }
    public Tournament? Tournament { get; set; }

    // Bảo mật: theo dõi đăng nhập thất bại
    public int FailedLoginCount { get; set; } = 0;
    public DateTime? LockedUntil { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public void Lock() => Status = AccountStatus.Locked;
    public void Unlock() { Status = AccountStatus.Active; FailedLoginCount = 0; LockedUntil = null; }

    /// <summary>Kiểm tra tài khoản có đang bị khóa tạm thời không (brute-force lockout)</summary>
    public bool IsTemporarilyLocked() =>
        LockedUntil.HasValue && LockedUntil.Value > DateTime.UtcNow;
}

public class Team
{
    public long Id { get; set; }
    [Required, MaxLength(100)] public string Name { get; set; } = "";
    [MaxLength(200)] public string? Contact { get; set; }
    public long CaptainId { get; set; }
    public UserAccount Captain { get; set; } = null!;
    public List<Athlete> Athletes { get; set; } = new();
}

public class Athlete
{
    public long Id { get; set; }
    public long TeamId { get; set; }
    public Team Team { get; set; } = null!;
    [Required, MaxLength(100)] public string FullName { get; set; } = "";
    [MaxLength(200)] public string? Contact { get; set; }
}

public class Tournament
{
    public long Id { get; set; }
    [Required, MaxLength(150)] public string Name { get; set; } = "";
    public string? Description { get; set; }
    public DateTime RegistrationStart { get; set; }
    public DateTime RegistrationEnd { get; set; }
    public int MaxTeams { get; set; }
    public int GroupCount { get; set; }
    [MaxLength(50)] public string Format { get; set; } = "RoundRobin";
    public TournamentStatus Status { get; set; } = TournamentStatus.Preparing;
    public string? OrganizerEmail { get; set; }
    public long? OrganizerUserId { get; set; }
    public long? RefereeUserId { get; set; }
    public List<TournamentRequest> Requests { get; set; } = new();

    public ScoringRule? Rule { get; set; }
    public List<TieBreakCriterion> TieBreaks { get; set; } = new();
    public List<TournamentGroup> Groups { get; set; } = new();
    public List<Court> Courts { get; set; } = new();
    public List<TimeSlot> Slots { get; set; } = new();

    public bool IsRegistrationOpen(DateTime now) =>
        Status == TournamentStatus.RegistrationOpen && now >= RegistrationStart && now <= RegistrationEnd;
    public bool IsFull(int registeredCount) => registeredCount >= MaxTeams;
    public bool IsConfigComplete() =>
        MaxTeams > 0 && GroupCount > 0 && RegistrationEnd > RegistrationStart && Rule != null && Rule.IsComplete();
}

public class TournamentRequest
{
    public long Id { get; set; }
    [Required, MaxLength(100)] public string OrganizerName { get; set; } = "";
    [Required, MaxLength(200), EmailAddress] public string OrganizerEmail { get; set; } = "";
    [Required, MaxLength(50)] public string OrganizerLoginId { get; set; } = "";
    [Required, MaxLength(150)] public string TournamentName { get; set; } = "";
    public string? Description { get; set; }
    public DateTime RegistrationStart { get; set; }
    public DateTime RegistrationEnd { get; set; }
    public int MaxTeams { get; set; }
    public int GroupCount { get; set; }
    public int PointsWin { get; set; } = 3;
    public int PointsDraw { get; set; } = 1;
    public int PointsLoss { get; set; }
    [MaxLength(100)] public string CourtName { get; set; } = "";
    [MaxLength(100)] public string Province { get; set; } = "";
    [MaxLength(300)] public string CourtAddress { get; set; } = "";
    public TournamentRequestStatus Status { get; set; } = TournamentRequestStatus.Pending;
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
}

public class GmailIntegration
{
    public int Id { get; set; }
    [Required, MaxLength(200)] public string SenderEmail { get; set; } = "";
    [Required] public string ProtectedRefreshToken { get; set; } = "";
    public DateTime ConnectedAt { get; set; } = DateTime.UtcNow;
}

public class ScoringRule
{
    public long Id { get; set; }
    public long TournamentId { get; set; }
    public Tournament Tournament { get; set; } = null!;
    public int PointsWin { get; set; }
    public int PointsDraw { get; set; }
    public int PointsLoss { get; set; }
    public bool IsComplete() => PointsWin > PointsDraw && PointsDraw >= PointsLoss;
}

public class TieBreakCriterion
{
    public long Id { get; set; }
    public long TournamentId { get; set; }
    public Tournament Tournament { get; set; } = null!;
    public int Priority { get; set; }
    [Required, MaxLength(50)] public string Criterion { get; set; } = "";
}

public class Registration
{
    public long Id { get; set; }
    public long TournamentId { get; set; }
    public Tournament Tournament { get; set; } = null!;
    public long TeamId { get; set; }
    public Team Team { get; set; } = null!;
    public RegistrationStatus Status { get; set; } = RegistrationStatus.Pending;
    public DateTime SubmittedAt { get; set; } = DateTime.Now;
    public string? RejectReason { get; set; }

    public void Approve() => Status = RegistrationStatus.Approved;
    public void Reject(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason)) throw new ArgumentException("Cần nhập lý do từ chối.");
        Status = RegistrationStatus.Rejected;
        RejectReason = reason;
    }
}

public class TournamentGroup
{
    public long Id { get; set; }
    public long TournamentId { get; set; }
    public Tournament Tournament { get; set; } = null!;
    [Required, MaxLength(50)] public string Name { get; set; } = "";
}

public class Court
{
    public long Id { get; set; }
    public long TournamentId { get; set; }
    public Tournament Tournament { get; set; } = null!;
    [Required, MaxLength(100)] public string Name { get; set; } = "";
    [MaxLength(100)] public string? Province { get; set; }
    [MaxLength(300)] public string? Address { get; set; }
    public bool Available { get; set; } = true;
}

public class TimeSlot
{
    public long Id { get; set; }
    public long TournamentId { get; set; }
    public Tournament Tournament { get; set; } = null!;
    public long CourtId { get; set; }          // bổ sung so với class diagram: khung giờ thuộc một sân
    public Court Court { get; set; } = null!;
    public DateOnly Day { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }

    public bool Overlaps(TimeSlot other) =>
        Day == other.Day && StartTime < other.EndTime && other.StartTime < EndTime;
}

public class Match
{
    public long Id { get; set; }
    public long GroupId { get; set; }
    public TournamentGroup Group { get; set; } = null!;
    public long TeamAId { get; set; }
    public Team TeamA { get; set; } = null!;
    public long TeamBId { get; set; }
    public Team TeamB { get; set; } = null!;
    public long? SlotId { get; set; }
    public TimeSlot? Slot { get; set; }
    public long? MainRefereeId { get; set; }
    public UserAccount? MainReferee { get; set; }
    public bool Published { get; set; }
    public MatchResult? Result { get; set; }

    public bool HasMainReferee() => MainRefereeId != null;
    public bool IsAssignedTo(long refereeId) => MainRefereeId == refereeId;
}

public class MatchResult
{
    public long Id { get; set; }
    public long MatchId { get; set; }
    public Match Match { get; set; } = null!;
    public int ScoreA { get; set; }
    public int ScoreB { get; set; }
    public ResultStatus Status { get; set; } = ResultStatus.Draft;
    public long EnteredBy { get; set; }
    public DateTime EnteredAt { get; set; } = DateTime.Now;
    public void Confirm() => Status = ResultStatus.Final;
}

public class RankingEntry
{
    public long Id { get; set; }
    public long GroupId { get; set; }
    public TournamentGroup Group { get; set; } = null!;
    public long TeamId { get; set; }
    public Team Team { get; set; } = null!;
    public int Played { get; set; }
    public int Points { get; set; }
    public int ScoreFor { get; set; }
    public int ScoreAgainst { get; set; }
    public int Rank { get; set; }
    public bool Provisional { get; set; }
}

public class AuditLog
{
    public long Id { get; set; }
    [MaxLength(100)] public string Target { get; set; } = "";
    public long ActorId { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.Now;
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public string? Reason { get; set; }
}

public class Notification
{
    public long Id { get; set; }
    public long RecipientId { get; set; }
    public UserAccount Recipient { get; set; } = null!;
    [Required] public string Message { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
