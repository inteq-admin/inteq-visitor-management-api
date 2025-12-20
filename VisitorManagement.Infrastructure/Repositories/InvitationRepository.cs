using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VisitorManagement.Core.Interfaces;
using VisitorManagement.Core.Services;
using VisitorManagement.Domain.Entities;
using VisitorManagement.Infrastructure.Data;
using VisitorManagement.Shared.Logging;

namespace VisitorManagement.Infrastructure.Repositories
{
    public class InvitationRepository : IInvitationRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogService _logService;
        public InvitationRepository(AppDbContext context, ILogService logService)
        {
            _context = context;
            _logService = logService;
        }

        public async Task<string> GetRunningCardNumberAsync(string tower)
        {
            try
            {                
                string sqlQuery = "EXEC sp_getUpdatesequenceCardNumber @Tower = {0}";

                var result = await Task.Run(() =>
                    _context.RunningCardViewModels
                        .FromSqlRaw(sqlQuery, tower)
                        .AsEnumerable()
                        .FirstOrDefault()
                );

                if (result == null || result.RunningCardNumber <= 0)
                    throw new InvalidOperationException($"No valid running card number found for tower: {tower}");


                return result.RunningCardNumber.ToString();
            }
            catch (Exception ex)
            {
                await _logService.ErrorAsync("DbError", "Failed to fetch running card number: ", ex, new
                {
                    Tower = tower
                });

                //throw new Exception($"Error while fetching running card number for tower '{tower}'.", ex);
                throw;
            }
        }


        public async Task<bool> SaveInvitationAsync(Invitation invitation)
        {
            try
            {
                await _context.Invitations.AddAsync(invitation);
                return await _context.SaveChangesAsync() > 0;
            }
            catch (DbUpdateException dbEx)
            {
                // throw new InvalidOperationException("Database Exception: "+ dbEx.InnerException.Message.ToString(), dbEx);

                throw;
                
            }
            catch (Exception ex)
            {
                //throw new Exception("An unexpected error occurred while saving the invitation.", ex);

                throw;

                
            }
        }

        public async Task<bool> UpdateInvitationEmailStatusAsync(Guid invitationId, bool isEmailSent, DateTime? emailSentAt)
        {
            try
            {
                var invitation = await _context.Invitations.FindAsync(invitationId);
                if (invitation == null)
                    return false;

                invitation.IsEmailSent = isEmailSent;
                invitation.EmailSentAt = emailSentAt;

                _context.Invitations.Update(invitation);
                return await _context.SaveChangesAsync() > 0;
            }
            catch (DbUpdateException dbEx)
            {
                var baseMessage = dbEx.InnerException?.Message ?? dbEx.Message;
                //throw new InvalidOperationException($"Failed to update email status in DB: {baseMessage}", dbEx);
                throw;

            }
            catch (Exception ex)
            {
                // throw new Exception("Unexpected error while updating invitation email status.", ex);
                throw;
            }
            
        }


        //public async Task<Invitation> GetByEmailAndDateRangeAsync(string email, DateOnly? from, DateOnly? to, string tower)
        //{
        //    //try
        //    //{
        //        return await _context.Invitations.FirstOrDefaultAsync(x =>
        //        x.RecipientEmail == email &&
        //        x.FromDate == from &&
        //        x.ToDate == to &&
        //        x.Tower == tower);
        //    //}
        //    //catch (Exception)
        //    //{

        //    //    throw;
        //    //}
        //}



        public async Task<Invitation?> GetByEmailAndDateRangeAsync( string email,DateOnly? from,DateOnly? to, string tower)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(tower) ||   from == null || to == null)
                    return null;

                
                var invitations = await _context.Invitations
                    .Where(x => x.RecipientEmail == email && x.Tower == tower)
                    .ToListAsync();  

                
                var invitation = invitations.FirstOrDefault(x =>
                    x.FromDate.HasValue && x.ToDate.HasValue &&
                    x.FromDate.Value == from.Value &&
                    x.ToDate.Value == to.Value);

                return invitation; 
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Invitation?> GetByEmailDateRangeAndCompanyAsync(string email,DateOnly? from, DateOnly? to, string tower, string companyId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(tower) ||  string.IsNullOrWhiteSpace(companyId) || from == null || to == null)
                    return null;

                
                var invitations = await _context.Invitations
                    .Where(x =>
                        x.RecipientEmail == email &&
                        x.Tower == tower &&
                        x.CompanyId == companyId &&
                        x.IsEmailSent == true)
                    .ToListAsync();  

                
                var invitation = invitations.FirstOrDefault(x =>
                    x.FromDate.HasValue && x.ToDate.HasValue &&
                    x.FromDate.Value == from.Value &&
                    x.ToDate.Value == to.Value);

                return invitation; 
            }
            catch (Exception)
            {
                throw;
            }
        }




    }
}
