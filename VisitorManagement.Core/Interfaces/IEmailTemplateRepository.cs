using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VisitorManagement.Domain.Entities;

namespace VisitorManagement.Core.Interfaces
{
    public interface IEmailTemplateRepository
    {
        Task<EmailTemplate> GetDefaultTemplateAsync();
    }
}
