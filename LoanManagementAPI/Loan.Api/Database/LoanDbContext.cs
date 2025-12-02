using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using LoanManagementAPI.Models;

namespace LoanManagementAPI.Database
{
    public class LoanDbContext : IdentityDbContext<User>
    {
        public LoanDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<LoanOfficer> LoanOfficers { get; set; }
        public DbSet<LoanRequest> LoanRequests { get; set; }
        public DbSet<BackgroundVerification> BackgroundVerifications { get; set; }
        public DbSet<LoanVerification> LoanVerifications { get; set; }
        public DbSet<HelpReport> HelpReports { get; set; }
        public DbSet<FeedbackQuestion> FeedbackQuestions { get; set; }
        public DbSet<CustomerFeedback> CustomerFeedbacks { get; set; }
    }
}

