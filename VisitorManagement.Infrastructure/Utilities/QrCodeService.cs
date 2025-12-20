using System;
using System.IO;
using QRCoder;
using QuestPDF.Fluent;
using VisitorManagement.Core.Interfaces;
using VisitorManagement.Infrastructure.Utilities;

namespace VisitorManagement.Infrastructure.Services
{
    public class QrCodeService : IQrCodeService
    {
        public string GenerateQrCodeData(DateOnly? fromDate, DateOnly? toDate, string cardNumber)
        {
            if (string.IsNullOrWhiteSpace(cardNumber))
                throw new ArgumentException("Card number is required.");

            return $"0{cardNumber}{fromDate:yyMMdd}0000{toDate:yyMMdd}2359";
        }

        public byte[] GenerateQrImageBytes(string qrCodeData)
        {
            var qrGenerator = new QRCodeGenerator();
            var qrCodeDataObj = qrGenerator.CreateQrCode(qrCodeData, QRCodeGenerator.ECCLevel.H);
            var qrCode = new PngByteQRCode(qrCodeDataObj);
            return qrCode.GetGraphic(20); // returns PNG byte array
        }

        public string ConvertQrToBase64(byte[] imageBytes)
        {
            return Convert.ToBase64String(imageBytes);
        }

        public byte[] GeneratePdfWithQr(byte[] qrImageBytes)
        {
            var document = new QrPdfDocument(qrImageBytes);
            return document.GeneratePdf();
        }

        public void SavePdfToDisk(byte[] pdfBytes, string filePath)
        {
            File.WriteAllBytes(filePath, pdfBytes);
        }

        public void SaveImageToDisk(byte[] imageBytes, string filePath)
        {
            File.WriteAllBytes(filePath, imageBytes);
        }
    }
}
