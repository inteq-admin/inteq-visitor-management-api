using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using VisitorManagement.Domain.Entities;
using VisitorManagement.Domain.ViewModel;

namespace VisitorManagement.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

               
        public DbSet<Invitation> Invitations { get; set; }
        public DbSet<ApiLog> ApiLogs { get; set; }
        public DbSet<EmailTemplate> EmailTemplates { get; set; }
        public DbSet<SmtpSettings> SmtpSettings { get; set; }
        public DbSet<RunningCardViewModel> RunningCardViewModels { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<RunningCardViewModel>().HasNoKey();
        }
    }

}
