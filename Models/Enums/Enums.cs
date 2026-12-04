namespace Paintball.Web.Models.Enums;

public enum Role { Admin, Organizer, Captain, Referee }
public enum AccountStatus { Active, Locked }
public enum TournamentStatus { Preparing, RegistrationOpen, TeamsLocked, GroupsDrawn, SchedulePublished, Finished }
public enum RegistrationStatus { Pending, Approved, Rejected }
public enum TournamentRequestStatus { Pending, Approved, Rejected }
public enum ResultStatus { Draft, PendingApproval, Final }
