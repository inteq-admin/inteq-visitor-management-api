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
    public class ApiLogRepository : IApiLogRepository
    {
        private readonly AppDbContext _context;

        public ApiLogRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task SaveLogAsync(ApiLog log)
        {
            if (log == null)
                throw new ArgumentNullException(nameof(log), "Log entry cannot be null.");

            try
            {
                await _context.ApiLogs.AddAsync(log);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                //throw new Exception("An error occurred while saving API log entry.", ex);
                throw;
            }
        }


    }

}
