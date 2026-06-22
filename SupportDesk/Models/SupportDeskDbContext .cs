using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace SupportDesk.Models
{
    public class SupportDeskDbContext : DbContext
    {
        public SupportDeskDbContext(DbContextOptions<SupportDeskDbContext> options)
            : base(options)
        {
        }

        // 👤 Users & Roles
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Department> Departments { get; set; }

        // 🛠 Services & Requests
        public DbSet<Service> Services { get; set; }
        public DbSet<ServiceRequest> ServiceRequests { get; set; }

        // 🚨 Incidents
        public DbSet<Incident> Incidents { get; set; }

        // 💻 Assets
        public DbSet<Asset> Assets { get; set; }

        public DbSet<AssetRequest> AssetRequests { get; set; }

        // 📚 Knowledge Base
        public DbSet<KnowledgeBase> KnowledgeBases { get; set; }

        // 💬 Communication
        public DbSet<Message> Messages { get; set; }
        public DbSet<TicketComment> TicketComments { get; set; }

        // 🔔 Notifications
        public DbSet<Notification> Notifications { get; set; }

        
        // 🏖 Leaves
        public DbSet<Leave> Leaves { get; set; }

        // 💰 Salaries
        public DbSet<Salary> Salaries { get; set; }
        public DbSet<IncidentMessage> IncidentMessages { get; set; }
        // 📊 Logs
        public DbSet<Log> Logs { get; set; }
        public DbSet<ServiceCategory> ServiceCategories { get; set; }
        public DbSet<KnowledgeCategory> KnowledgeCategories { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // map to existing tables
            modelBuilder.Entity<User>().ToTable("Users");
            modelBuilder.Entity<Role>().ToTable("Roles");
            modelBuilder.Entity<Department>().ToTable("Departments");

            modelBuilder.Entity<Service>().ToTable("Services");
            modelBuilder.Entity<ServiceRequest>().ToTable("ServiceRequests");

            modelBuilder.Entity<Incident>().ToTable("Incidents");

            modelBuilder.Entity<Asset>().ToTable("Assets");

            modelBuilder.Entity<KnowledgeBase>().ToTable("KnowledgeBase");

            modelBuilder.Entity<Message>().ToTable("Messages");
            modelBuilder.Entity<TicketComment>().ToTable("TicketComments");

            modelBuilder.Entity<Notification>().ToTable("Notifications");

            modelBuilder.Entity<Leave>().ToTable("Leaves");
            modelBuilder.Entity<ServiceCategory>().ToTable("ServiceCategories");
            modelBuilder.Entity<KnowledgeCategory>().ToTable("KnowledgeCategories");
            modelBuilder.Entity<Salary>().ToTable("Salaries");

            modelBuilder.Entity<Log>().ToTable("Logs");
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<IncidentMessage>()
                .HasOne(x => x.Sender)
                .WithMany()
                .HasForeignKey(x => x.SenderId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<IncidentMessage>()
                .HasOne(x => x.Incident)
                .WithMany(x => x.Messages)
                .HasForeignKey(x => x.IncidentId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}