using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VisitorManagement.Core.Interfaces;
using VisitorManagement.Domain.Entities;
using VisitorManagement.Infrastructure.Data;

namespace VisitorManagement.Infrastructure.Repositories
{
    public class EmailTemplateRepository : IEmailTemplateRepository
    {
        private readonly AppDbContext _context;

        public EmailTemplateRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<EmailTemplate> GetDefaultTemplateAsync()
        {
            try
            {
                var template = await _context.EmailTemplates.FirstOrDefaultAsync();

                if (template == null)
                    throw new InvalidOperationException("Default email template not found in the database.");

                return template;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving the default email template.", ex);
            }
        }
    }
}
