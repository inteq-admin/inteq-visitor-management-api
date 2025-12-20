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
    public class SmtpSettingsRepository : ISmtpSettingsRepository
    {
        private readonly AppDbContext _context;

        public SmtpSettingsRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<SmtpSettings> GetSettingsAsync()
        {
            

            try
            {
                var settings = await _context.SmtpSettings.FirstOrDefaultAsync();

                if (settings == null)
                    throw new InvalidOperationException("SMTP settings not found in the database.");

                return settings;

            }
            catch (Exception ex) {

                throw new Exception("An error occurred while fetching SMTP settings.", ex);
            }
        }
    }
}
