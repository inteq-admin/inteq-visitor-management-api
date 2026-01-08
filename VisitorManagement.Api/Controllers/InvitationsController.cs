using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using VisitorManagement.Core.Common;
using VisitorManagement.Core.DTOs.Request;
using VisitorManagement.Core.DTOs.Response;
using VisitorManagement.Core.Interfaces;
using VisitorManagement.Core.Services;
using VisitorManagement.Domain.Entities;
using VisitorManagement.Shared.Logging;

namespace VisitorManagement.Api.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class InvitationsController : ControllerBase
    {
        private readonly IInvitationService _invitationService;
        private readonly IApiLogService _apiLogService;
        private readonly ILogService _logService;
        public InvitationsController(IInvitationService invitationService, IApiLogService apiLogService, ILogService logService)
        {
            _invitationService = invitationService;
            _apiLogService = apiLogService;
            _logService = logService; 
        }

        [HttpPost("UploadInvitation")]
        public async Task<IActionResult> UploadInvitation([FromBody] InvitationRequestDto request)
        {
            var traceId = HttpContext.Items["TraceId"]?.ToString() ?? Guid.NewGuid().ToString();

            if (request?.Invitations == null || !request.Invitations.Any())
            {
                await _logService.InfoAsync("UploadInvitation_ValidationFailed", "No invitations provided", new { TraceId = traceId });

                return BadRequest(new ApiResponse<object>
                {
                    Status = false,
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = "No invitations provided.",
                    Data = null
                });
            }


            try
            {
                //var result = await _invitationService.SendBulkInvitationsAsync(request);
                //return StatusCode(StatusCodes.Status201Created, new ApiResponse<BulkInvitationResponse>
                //{
                //    Status = true,
                //    StatusCode = StatusCodes.Status201Created,
                //    Message = "Invitations uploaded successfully",
                //    //Data = new BulkInvitationResponse { UploadedCount = uploadedCount }
                //    Data = result
                //});



                var result = await _invitationService.SendBulkInvitationsAsync(request);

                // Return directly with result’s own structure
                return StatusCode(result.StatusCode, new
                {
                    message = result.Message,
                    status = result.Status,                                      
                    data = new
                    {
                        uploadedCount = result.UploadedCount,
                        invitations = result.Invitations
                    },
                    statusCode = result.StatusCode
                });
            }
            catch (Exception ex)
            {

                throw;
            }

        }


        [HttpPost("ResendInvitation")]
        public async Task<IActionResult> ResendInvitation([FromBody] ResendInvitationRequestDto request)
        {
            try
            {
                //var result = await _invitationService.ResendInvitationAsync(request);
                //return StatusCode(StatusCodes.Status201Created, new ApiResponse<BulkInvitationResponse>
                //{
                //    Status = true,
                //    StatusCode = StatusCodes.Status201Created,
                //    Message = "Invitations resent successfully",
                //    Data = result
                //});

                var result = await _invitationService.ResendInvitationAsync(request);

                return StatusCode(result.StatusCode, new
                {
                    message = result.Message,
                    status = result.Status,             
                    data = new
                    {
                        UploadedCount = result.UploadedCount,
                        Invitations = result.Invitations
                    },
                    statusCode = result.StatusCode
                });
            }
            catch (Exception ex)
            {
                throw;
            }
        }

    }
}
