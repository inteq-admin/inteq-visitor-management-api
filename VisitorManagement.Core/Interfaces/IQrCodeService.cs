using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisitorManagement.Core.Interfaces
{
    public interface IQrCodeService
    {
        string GenerateQrCodeData(DateOnly? fromDate, DateOnly? toDate, string cardNumber);
        byte[] GenerateQrImageBytes(string qrCodeData);
        string ConvertQrToBase64(byte[] imageBytes);
    }
}
