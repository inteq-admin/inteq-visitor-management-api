using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VisitorManagement.Core.DTOs.Response;

namespace VisitorManagement.Core.Common
{
    public class ApiResponse<T>
    {
        public string Message { get; set; }
        public bool Status { get; set; }

        [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
        public T Data { get; set; }
        public int StatusCode { get; set; }

   
    }
}
