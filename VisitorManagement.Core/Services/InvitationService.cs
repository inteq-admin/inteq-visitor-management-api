using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using VisitorManagement.Core.Common;
using VisitorManagement.Core.DTOs.Request;
using VisitorManagement.Core.DTOs.Response;
using VisitorManagement.Core.Interfaces;
using VisitorManagement.Domain.Entities;

namespace VisitorManagement.Core.Services
{
    public class InvitationService : IInvitationService
    {
        private readonly IInvitationRepository _invitationRepository;
        private readonly IEmailService _emailService;
        private readonly IApiLogService _apiLogService;
        private readonly IQrCodeService _qrCodeService;
        private readonly string _qrFolderPath;

        public InvitationService(IInvitationRepository invitationRepository, IEmailService emailService, IApiLogService apiLogService, IQrCodeService qrCodeService)
        {
            _invitationRepository = invitationRepository ?? throw new ArgumentNullException(nameof(invitationRepository));
            _emailService = emailService ?? throw new ArgumentNullException(nameof(emailService));
            _apiLogService = apiLogService ?? throw new ArgumentNullException(nameof(apiLogService));
            _qrCodeService = qrCodeService ?? throw new ArgumentNullException(nameof(qrCodeService));


            try
            {
                string binPath = AppDomain.CurrentDomain.BaseDirectory;
                _qrFolderPath = Path.Combine(binPath, "QRCodes");

                if (!Directory.Exists(_qrFolderPath))
                    Directory.CreateDirectory(_qrFolderPath);
            }
            catch (Exception ex)
            {
                // Log folder creation issue
                // _apiLogService?.LogErrorAsync("Failed to create QR folder", "InvitationService.Constructor", ex.Message).Wait();
                throw;
            }
        }

        //public async Task<BulkInvitationResponse> SendBulkInvitationsAsync(InvitationRequestDto invitationRequestDto)
        //{
        //    var response = new BulkInvitationResponse();
        //    int uploadedCount = 0;
        //    string staffNumber = string.Empty;

        //    foreach (var invitation in invitationRequestDto.Invitations)
        //    {

        //        bool isSaved = false;
        //        bool isEmailSent = false;
        //        string remarks = string.Empty;
        //        string fullImagePath = string.Empty;
        //        string qrBase64 = string.Empty;
        //        string cardNumber = string.Empty;
        //        string qrData = string.Empty;
        //        string fileName = string.Empty;
        //        byte[] qrBytes = null;



        //        try
        //        {

        //            cardNumber = await _invitationRepository.GetRunningCardNumberAsync(invitationRequestDto.Tower);
        //            qrData = _qrCodeService.GenerateQrCodeData(invitation.FromDate, invitation.ToDate, cardNumber);
        //            qrBytes = _qrCodeService.GenerateQrImageBytes(qrData);
        //            qrBase64 = _qrCodeService.ConvertQrToBase64(qrBytes);

        //            fileName = $"QR_{cardNumber}_{DateTime.UtcNow.Ticks}.jpeg";

        //            fullImagePath = Path.Combine(_qrFolderPath, fileName);

        //            await File.WriteAllBytesAsync(fullImagePath, qrBytes);


        //            var entity = new Invitation
        //            {
        //                RecipientEmail = invitation.RecipientEmail,
        //                FromDate = invitation.FromDate,
        //                ToDate = invitation.ToDate,
        //                Tower = invitationRequestDto.Tower,
        //                CardNumber = cardNumber,
        //                QRCode = qrData,
        //                QRCodeBase64 = qrBase64,
        //                CompanyId = invitationRequestDto.CompanyId,
        //                CompanyName = invitationRequestDto.CompanyName,
        //                CreatedBy = invitationRequestDto.StaffID,
        //                StaffNumber = invitationRequestDto.StaffID,
        //                Remarks = invitationRequestDto.Remarks,
        //                IsEmailSent = false,
        //            };

        //            var saved = await _invitationRepository.SaveInvitationAsync(entity);

        //            if (saved)
        //            {


        //                var placeholders = new Dictionary<string, string>
        //                {
        //                    { "#Name", invitation.RecipientEmail ?? "" },
        //                    { "#Company", invitationRequestDto.CompanyName ?? "" },
        //                    { "#Tower", invitationRequestDto.Tower ?? "" },
        //                    { "#FromDate", invitation.FromDate.HasValue ? invitation.FromDate.Value.ToString("yyyy-MM-dd") : "" },
        //                    { "#ToDate", invitation.ToDate.HasValue ? invitation.ToDate.Value.ToString("yyyy-MM-dd") : "" },
        //                    { "#Unit", "" }
        //                };

        //                isSaved = true;

        //                bool emailSent = await _emailService.SendEmailAsync(
        //                    invitation.RecipientEmail,
        //                    "Invitation",
        //                    qrBase64,
        //                    fullImagePath,
        //                    placeholders
        //                );


        //                if (emailSent)
        //                {
        //                    isEmailSent = true;
        //                    entity.IsEmailSent = true;
        //                    entity.EmailSentAt = DateTime.UtcNow;

        //                    await _invitationRepository.UpdateInvitationEmailStatusAsync(
        //                        entity.Id, entity.IsEmailSent, entity.EmailSentAt
        //                    );
        //                }

        //                uploadedCount++;

        //                await _apiLogService.LogInfoAsync(
        //                       $"Invitation uploaded and email sent to {entity.RecipientEmail}.",
        //                       "UploadInvitation",
        //                       "",
        //                       System.Text.Json.JsonSerializer.Serialize(invitation));

        //            }


        //        }


        //        catch (Exception ex)
        //        {                   
        //            throw;
        //        }


        //        remarks = isSaved
        //       ? (isEmailSent ? "Email sent successfully." : "Invitation saved but email failed.")
        //       : "Invitation not saved.";

        //        response.Invitations.Add(new InvitationStatusDto
        //        {
        //            Email = invitation.RecipientEmail,
        //            IsInvitationUploaded = isSaved,
        //            IsEmailSent = isEmailSent,
        //            Remarks = remarks
        //        });

        //        if (isSaved)
        //            response.UploadedCount++;



        //    }

        //    return response;
        //}


        public async Task<BulkInvitationResponse> SendBulkInvitationsAsync(InvitationRequestDto invitationRequestDto)
        {
            var response = new BulkInvitationResponse();
            bool allDuplicates = true;

            foreach (var invitation in invitationRequestDto.Invitations)
            {
                bool isSaved = false;
                bool isEmailSent = false;
                string remarks = string.Empty;

                try
                {
                    // Step 1: Check for duplicate entry
                    var existingInvitation = await _invitationRepository.GetByEmailDateRangeAndCompanyAsync(
                        invitation.RecipientEmail,
                        invitation.FromDate,
                        invitation.ToDate,
                        invitationRequestDto.Tower,
                        invitationRequestDto.CompanyId
                    );

                    if (existingInvitation != null)
                    {
                        // Found duplicate skip
                        remarks = $"Invitation already exists for recipientEmail: {invitation.RecipientEmail}";
                        response.Invitations.Add(new InvitationStatusDto
                        {
                            Email = invitation.RecipientEmail,
                            IsInvitationUploaded = false,
                            IsEmailSent = false,
                            Remarks = remarks
                        });

                        await _apiLogService.LogInfoAsync(
                            remarks,
                            "UploadInvitation",
                            "",
                            System.Text.Json.JsonSerializer.Serialize(invitation));

                        continue; // skip further processing for this invitation
                    }

                    allDuplicates = false; // At least one new record found

                    // Step 2: Generate QR
                    var cardNumber = await _invitationRepository.GetRunningCardNumberAsync(invitationRequestDto.Tower);
                    var qrData = _qrCodeService.GenerateQrCodeData(invitation.FromDate, invitation.ToDate, cardNumber);
                    var qrBytes = _qrCodeService.GenerateQrImageBytes(qrData);
                    var qrBase64 = _qrCodeService.ConvertQrToBase64(qrBytes);
                    var fileName = $"QR_{cardNumber}_{DateTime.UtcNow.Ticks}.jpeg";
                    var fullImagePath = Path.Combine(_qrFolderPath, fileName);
                    await File.WriteAllBytesAsync(fullImagePath, qrBytes);

                    // Step 3: Save new invitation
                    var entity = new Invitation
                    {
                        RecipientEmail = invitation.RecipientEmail,
                        FromDate = invitation.FromDate,
                        ToDate = invitation.ToDate,
                        Tower = invitationRequestDto.Tower,
                        CardNumber = cardNumber,
                        QRCode = qrData,
                        QRCodeBase64 = qrBase64,
                        CompanyId = invitationRequestDto.CompanyId,
                        CompanyName = invitationRequestDto.CompanyName,
                        CreatedBy = invitationRequestDto.StaffID,
                        StaffNumber = invitationRequestDto.StaffID,
                        Remarks = invitationRequestDto.Remarks,
                        IsEmailSent = false,
                    };

                    var saved = await _invitationRepository.SaveInvitationAsync(entity);

                    if (saved)
                    {
                        // Step 4: Send Email
                        var placeholders = new Dictionary<string, string>
                {
                    { "#Name", invitation.RecipientEmail ?? "" },
                    { "#Company", invitationRequestDto.CompanyName ?? "" },
                    { "#Tower", invitationRequestDto.Tower ?? "" },
                    { "#FromDate", invitation.FromDate.HasValue ? invitation.FromDate.Value.ToString("yyyy-MM-dd") : "" },
                    { "#ToDate", invitation.ToDate.HasValue ? invitation.ToDate.Value.ToString("yyyy-MM-dd") : "" },
                    { "#Unit", "" }
                };

                        isSaved = true;
                        bool emailSent;
                        try
                        {
                           emailSent = await _emailService.SendEmailAsync(
                           invitation.RecipientEmail,
                           "Invitation",
                           qrBase64,
                           fullImagePath,
                           placeholders
                       );
                        }
                        catch (Exception)
                        {

                            emailSent = false;
                        }

                        if (emailSent)
                        {
                            isEmailSent = true;
                            entity.IsEmailSent = true;
                            entity.EmailSentAt = DateTime.UtcNow;

                            await _invitationRepository.UpdateInvitationEmailStatusAsync(
                                entity.Id, entity.IsEmailSent, entity.EmailSentAt
                            );
                        }

                        remarks = isEmailSent
                            ? "Email sent successfully."
                            : "Invitation saved but email failed.";

                        await _apiLogService.LogInfoAsync(
                            $"Invitation uploaded and email sent to {entity.RecipientEmail}.",
                            "UploadInvitation",
                            "",
                            System.Text.Json.JsonSerializer.Serialize(invitation));

                        response.UploadedCount++;
                    }
                }
                catch (Exception ex)
                {
                    throw;
                }

                // Step 5: Add final result to response
                response.Invitations.Add(new InvitationStatusDto
                {
                    Email = invitation.RecipientEmail,
                    IsInvitationUploaded = isSaved,
                    IsEmailSent = isEmailSent,
                    Remarks = remarks
                });
            }

            // Step 6: Handle 409 Conflict for all-duplicate case
            //if (allDuplicates)
            //{
            //    throw new Exception("Invitation already exists.");
            //}

            //return response;



            // Step 6: Handle response status
            if (allDuplicates)
            {
                throw new Exception("Invitation already exists.");
            }
            else if (response.Invitations.Any(x => !x.IsInvitationUploaded || !x.IsEmailSent))
            {
                response.Status = true;
                response.Message = "Some invitations uploaded successfully, others failed.";
                response.StatusCode = 206;
            }
            else
            {
                response.Status = true;
                response.Message = "Invitations uploaded successfully.";
                response.StatusCode = 201;
            }

            return response;




        }



        public async Task<BulkInvitationResponse> ResendInvitationAsync(ResendInvitationRequestDto dto)
        {
            var response = new BulkInvitationResponse();

            bool isSaved = false;
            bool isEmailSent = false;
            string remarks = string.Empty;

            try
            {
                var invitation = await _invitationRepository.GetByEmailAndDateRangeAsync(dto.RecipientEmail, dto.FromDate, dto.ToDate, dto.Tower);

                string qrBase64 = string.Empty;
                string imagePath = string.Empty;
                string cardNumber = string.Empty;
                string qrData = string.Empty;
                string fullImagePath = string.Empty;
                byte[] qrBytes = null;
                string fileName = string.Empty;
                string qrFolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "QRCodes");

                if (!Directory.Exists(qrFolderPath)) Directory.CreateDirectory(qrFolderPath);

                if (invitation == null)
                {
                    // Generate new invitation
                    cardNumber = await _invitationRepository.GetRunningCardNumberAsync(dto.Tower);
                    qrData = _qrCodeService.GenerateQrCodeData(dto.FromDate, dto.ToDate, cardNumber);
                    qrBytes = _qrCodeService.GenerateQrImageBytes(qrData);
                    qrBase64 = _qrCodeService.ConvertQrToBase64(qrBytes);

                    fileName = $"QR_{cardNumber}_{DateTime.UtcNow.Ticks}.jpeg";
                    fullImagePath = Path.Combine(qrFolderPath, fileName);
                    await File.WriteAllBytesAsync(fullImagePath, qrBytes);

                    var newInvitation = new Invitation
                    {
                        RecipientEmail = dto.RecipientEmail,
                        FromDate = dto.FromDate,
                        ToDate = dto.ToDate,
                        Tower = dto.Tower,
                        CardNumber = cardNumber,
                        QRCode = qrData,
                        QRCodeBase64 = qrBase64,
                        CompanyId = dto.CompanyId,
                        CompanyName = dto.CompanyName,
                        StaffNumber = dto.staffID,
                        CreatedBy = dto.staffID,
                        Remarks = dto.Remarks,
                        IsEmailSent = false
                    };

                    isSaved = await _invitationRepository.SaveInvitationAsync(newInvitation);
                    invitation = newInvitation;
                }
                else
                {
                    // Reuse existing card and regenerate QR
                    cardNumber = invitation.CardNumber;
                    qrData = _qrCodeService.GenerateQrCodeData(dto.FromDate, dto.ToDate, cardNumber);
                    qrBytes = _qrCodeService.GenerateQrImageBytes(qrData);
                    qrBase64 = _qrCodeService.ConvertQrToBase64(qrBytes);

                    fileName = $"QR_{cardNumber}_{DateTime.UtcNow.Ticks}.jpeg";
                    fullImagePath = Path.Combine(qrFolderPath, fileName);
                    await File.WriteAllBytesAsync(fullImagePath, qrBytes);
                }

                var placeholders = new Dictionary<string, string>
                        {
                            { "#Name", invitation.RecipientEmail ?? "" },
                            { "#Company", dto.CompanyName ?? "" },
                            { "#Tower", dto.Tower ?? "" },
                            { "#FromDate", invitation.FromDate.HasValue ? invitation.FromDate.Value.ToString("yyyy-MM-dd") : "" },
                            { "#ToDate", invitation.ToDate.HasValue ? invitation.ToDate.Value.ToString("yyyy-MM-dd") : "" },
                            { "#Unit", "" }
                        };

                try
                {
                    isEmailSent = await _emailService.SendEmailAsync(
                    dto.RecipientEmail,
                    "Invitation Resend",
                    qrBase64,
                    fullImagePath,
                    placeholders
                );
                }
                catch (Exception)
                {

                    isEmailSent = false;
                }

                if (isEmailSent)
                {
                    invitation.IsEmailSent = true;
                    invitation.EmailSentAt = DateTime.UtcNow;
                    await _invitationRepository.UpdateInvitationEmailStatusAsync(
                        invitation.Id, invitation.IsEmailSent, invitation.EmailSentAt
                    );
                }

                remarks = isSaved
                    ? (isEmailSent ? "Email resent successfully." : "Email resend failed.")
                    : (isEmailSent ? "Email resent successfully." : "Email resend failed.");

                response.UploadedCount = 1;
                response.Invitations.Add(new InvitationStatusDto
                {
                    Email = dto.RecipientEmail,
                    IsInvitationUploaded = true,
                    IsEmailSent = isEmailSent,
                    Remarks = remarks
                });

                await _apiLogService.LogInfoAsync(
                    $"Resend invitation process completed for {dto.RecipientEmail}.",
                    "ResendInvitation",
                    dto.staffID,
                    System.Text.Json.JsonSerializer.Serialize(dto)
                );





                if (response.Invitations.Any(x => !x.IsInvitationUploaded || !x.IsEmailSent))
                {
                    response.Status = true;
                    response.Message = "Email partally resent successfully.";
                    response.StatusCode = 206;
                }
                else
                {
                    response.Status = true;
                    response.Message = "Email resent successfully.";
                    response.StatusCode = 201;
                }

                return response;










               // return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }


    }
}
