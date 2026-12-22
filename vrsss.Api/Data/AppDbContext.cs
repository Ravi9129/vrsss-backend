using Microsoft.EntityFrameworkCore;
using vrsss.Api.Entities;

namespace vrsss.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<UserSession> UserSessions => Set<UserSession>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<JobMaster> JobMasters => Set<JobMaster>();
    public DbSet<Job> Jobs => Set<Job>();
    public DbSet<JobApplication> JobApplications => Set<JobApplication>();
    public DbSet<Resume> Resumes => Set<Resume>();
    public DbSet<ContactEnquiry> ContactEnquiries => Set<ContactEnquiry>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Interview> Interviews => Set<Interview>();
    public DbSet<Candidate> Candidates => Set<Candidate>();
    public DbSet<ApplicationStatusChange> ApplicationStatusChanges => Set<ApplicationStatusChange>();
    public DbSet<ApplicationNote> ApplicationNotes => Set<ApplicationNote>();
    public DbSet<CandidateResume> CandidateResumes => Set<CandidateResume>();
    public DbSet<SavedJob> SavedJobs => Set<SavedJob>();
    public DbSet<InterviewScorecard> InterviewScorecards => Set<InterviewScorecard>();
    public DbSet<InterviewAttendance> InterviewAttendances => Set<InterviewAttendance>();
    public DbSet<Offer> Offers => Set<Offer>();
    public DbSet<EmailMessage> EmailMessages => Set<EmailMessage>();
    public DbSet<PasswordReset> PasswordResets => Set<PasswordReset>();
    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
}
