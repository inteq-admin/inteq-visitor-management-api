using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VisitorManagement.Core.Common;
using VisitorManagement.Core.DTOs.Request;
using VisitorManagement.Core.DTOs.Response;
using VisitorManagement.Domain.Entities;

namespace VisitorManagement.Core.Interfaces
{
    public interface IInvitationService
    {
        Task<BulkInvitationResponse> SendBulkInvitationsAsync(InvitationRequestDto invitations);
        //Task<ApiResponse<object>> ResendInvitationAsync(ResendInvitationRequestDto request);
        Task<BulkInvitationResponse> ResendInvitationAsync(ResendInvitationRequestDto request);

    }
}
