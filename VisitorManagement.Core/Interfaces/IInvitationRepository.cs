using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VisitorManagement.Domain.Entities;

namespace VisitorManagement.Core.Interfaces
{
    public interface IInvitationRepository
    {
        Task<string> GetRunningCardNumberAsync(string tower);
        Task<bool> SaveInvitationAsync(Invitation invitation);
        Task<bool> UpdateInvitationEmailStatusAsync(Guid invitationId, bool isEmailSent, DateTime? emailSentAt);
        Task<Invitation> GetByEmailAndDateRangeAsync(string email, DateOnly? from, DateOnly? to, string tower);

        Task<Invitation> GetByEmailDateRangeAndCompanyAsync(string email, DateOnly? from, DateOnly? to, string tower,string companyId);


    }
}
