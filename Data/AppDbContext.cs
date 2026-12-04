using Microsoft.EntityFrameworkCore;
using Paintball.Web.Models.Entities;

namespace Paintball.Web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<UserAccount> Users => Set<UserAccount>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Athlete> Athletes => Set<Athlete>();
    public DbSet<Tournament> Tournaments => Set<Tournament>();
    public DbSet<ScoringRule> ScoringRules => Set<ScoringRule>();
    public DbSet<TieBreakCriterion> TieBreaks => Set<TieBreakCriterion>();
    public DbSet<Registration> Registrations => Set<Registration>();
    public DbSet<TournamentGroup> Groups => Set<TournamentGroup>();
    public DbSet<Court> Courts => Set<Court>();
    public DbSet<TimeSlot> TimeSlots => Set<TimeSlot>();
    public DbSet<Match> Matches => Set<Match>();
    public DbSet<MatchResult> MatchResults => Set<MatchResult>();
    public DbSet<RankingEntry> Rankings => Set<RankingEntry>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<TournamentRequest> TournamentRequests => Set<TournamentRequest>();
    public DbSet<GmailIntegration> GmailIntegrations => Set<GmailIntegration>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<UserAccount>().HasIndex(x => x.LoginId).IsUnique();
        // Tên bảng trong database hiện có (được tạo với tên entity, không theo alias DbSet).
        b.Entity<TournamentGroup>().ToTable("tournamentgroups");
        b.Entity<RankingEntry>().ToTable("rankingentries");
        b.Entity<TieBreakCriterion>().ToTable("tiebreakcriteria");
        b.Entity<UserAccount>().Property(x => x.Role).HasConversion<string>().HasMaxLength(20);
        b.Entity<TournamentRequest>().Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Entity<UserAccount>().Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Entity<Tournament>().Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
        b.Entity<Registration>().Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Entity<MatchResult>().Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Entity<MatchResult>().ToTable("MatchResults", table =>
            table.HasCheckConstraint("CK_MatchResults_Status", "`Status` IN ('Draft', 'PendingApproval', 'Final')"));

        b.Entity<Team>().HasOne(t => t.Captain).WithMany()
            .HasForeignKey(t => t.CaptainId).OnDelete(DeleteBehavior.Restrict);

        b.Entity<Tournament>().HasOne(t => t.Rule).WithOne(r => r.Tournament)
            .HasForeignKey<ScoringRule>(r => r.TournamentId);

        // Một đội chỉ đăng ký một lần cho một giải
        b.Entity<Registration>().HasIndex(r => new { r.TournamentId, r.TeamId }).IsUnique();

        // Match có hai khóa tới Team: phải chặn cascade
        b.Entity<Match>().HasOne(m => m.TeamA).WithMany()
            .HasForeignKey(m => m.TeamAId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Match>().HasOne(m => m.TeamB).WithMany()
            .HasForeignKey(m => m.TeamBId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Match>().HasOne(m => m.MainReferee).WithMany()
            .HasForeignKey(m => m.MainRefereeId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Match>().HasOne(m => m.Slot).WithMany()
            .HasForeignKey(m => m.SlotId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Match>().HasOne(m => m.Group).WithMany()
            .HasForeignKey(m => m.GroupId).OnDelete(DeleteBehavior.Restrict);

        // Một khung giờ tối đa một trận (lớp bảo vệ thứ hai cho NFR-08)
        b.Entity<Match>().HasIndex(m => m.SlotId).IsUnique();

        b.Entity<MatchResult>().HasOne(r => r.Match).WithOne(m => m.Result)
            .HasForeignKey<MatchResult>(r => r.MatchId);

        b.Entity<TimeSlot>().HasOne(s => s.Court).WithMany()
            .HasForeignKey(s => s.CourtId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<TimeSlot>().HasOne(s => s.Tournament).WithMany(t => t.Slots)
            .HasForeignKey(s => s.TournamentId).OnDelete(DeleteBehavior.Restrict);

        b.Entity<RankingEntry>().HasIndex(r => new { r.GroupId, r.TeamId }).IsUnique();
        b.Entity<RankingEntry>().HasOne(r => r.Group).WithMany()
            .HasForeignKey(r => r.GroupId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<RankingEntry>().HasOne(r => r.Team).WithMany()
            .HasForeignKey(r => r.TeamId).OnDelete(DeleteBehavior.Restrict);

        b.Entity<Registration>().HasOne(r => r.Team).WithMany()
            .HasForeignKey(r => r.TeamId).OnDelete(DeleteBehavior.Restrict);
    }
}
