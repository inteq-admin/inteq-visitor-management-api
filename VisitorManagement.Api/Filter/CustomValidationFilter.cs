using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using VisitorManagement.Core.Interfaces;
using VisitorManagement.Shared.Logging;

namespace VisitorManagement.Api.Filter
{
    public class CustomValidationFilter : IActionFilter
    {
        private readonly IApiLogService _apiLogService;
        private readonly ILogService _logService;
        public CustomValidationFilter(IApiLogService apiLogService, ILogService logService)
        {
            _apiLogService = apiLogService;
            _logService = logService;
        }

        public async void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                // ✅ Detect invalid DateTime formats properly
                var hasDateFormatError = context.ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Any(e =>
                        e.Exception is FormatException ||
                        e.Exception is InvalidCastException ||
                        (!string.IsNullOrEmpty(e.ErrorMessage) &&
                         (e.ErrorMessage.Contains("could not be converted", StringComparison.OrdinalIgnoreCase) ||
                          e.ErrorMessage.Contains("not valid", StringComparison.OrdinalIgnoreCase) ||
                          e.ErrorMessage.Contains("valid value", StringComparison.OrdinalIgnoreCase)))
                    );

                if (hasDateFormatError)
                {
                    context.Result = new JsonResult(new
                    {
                        status = false,
                        message = "Invalid date format. Expected format: YYYY-MM-DD",
                        statusCode = 422
                    })
                    { StatusCode = 422 };
                    return;
                }

                // ✅ Detect invalid email
                var hasEmailError = context.ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Any(e =>
                        e.ErrorMessage.Contains("email", StringComparison.OrdinalIgnoreCase) ||
                        e.ErrorMessage.Contains("email address", StringComparison.OrdinalIgnoreCase));

                if (hasEmailError)
                {
                    context.Result = new JsonResult(new
                    {
                        status = false,
                        message = "Invalid email format. Please provide a valid email address.",
                        statusCode = 422
                    })
                    { StatusCode = 422 };
                    return;
                }

                // ✅ Handle missing/invalid required fields
                var missingFields = string.Join(", ",
                    context.ModelState
                        .Where(x => x.Value.Errors.Count > 0)
                        .Select(x => CleanFieldName(x.Key)));



                var missingFieldDetails = context.ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .Select(x => new
                    {
                        FieldPath = x.Key, // e.g. "Invitations[0].FromDate"
                        Errors = x.Value.Errors.Select(e => e.ErrorMessage).ToList()
                    })
                    .ToList();



                if (missingFieldDetails.Any())
                {
                    var missingFieldNames = string.Join(", ", missingFieldDetails.Select(f => f.FieldPath));
                    var traceId = Guid.NewGuid().ToString();
                    var endpoint = context.HttpContext.Request.Path.Value;

                    // ✅ Step 2: Prepare log details with exact missing fields
                    var logDetails = new
                    {
                        TraceId = traceId,
                        Endpoint = endpoint,
                        StatusCode = 400,
                        Message = $"Invalid request format. Missing or invalid fields: {missingFieldNames}",
                        MissingFields = missingFieldDetails,
                        Exception = "Model validation failed",
                        RequestPayload = context.ActionArguments,
                        Timestamp = DateTime.UtcNow
                    };

                    // ✅ Step 3: Log in both DB and File
                    var serializerOptions = new System.Text.Json.JsonSerializerOptions
                    {
                        WriteIndented = true,
                        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                    };

                    await _logService.InfoAsync("ValidationFailed", "Model validation failed", logDetails);
                    
                }

                if (!string.IsNullOrEmpty(missingFields))
                {
                    context.Result = new JsonResult(new
                    {
                        status = false,
                        message = $"Invalid request format. Missing required fields: {missingFields}",
                        statusCode = 400
                    })
                    { StatusCode = 400 };
                    return;
                }




            }




            // Step 2️⃣: Business rule — FromDate should not be greater than ToDate
            foreach (var arg in context.ActionArguments.Values)
            {
                if (arg == null) continue;

                //var invitationsProp = arg.GetType().GetProperty("Invitations");
                //if (invitationsProp == null) continue;

                //var invitations = invitationsProp.GetValue(arg) as IEnumerable<object>;
                //if (invitations == null) continue;




                // 🧩 Step 1: Check if it's a bulk upload or single invitation
                IEnumerable<object> invitations;

                var invitationsProp = arg.GetType().GetProperty("Invitations");
                if (invitationsProp != null)
                    invitations = invitationsProp.GetValue(arg) as IEnumerable<object>;
                else
                    invitations = new List<object> { arg }; // ✅ single invitation case (Resend)

                if (invitations == null) continue;



                foreach (var invite in invitations)
                {
                    var fromDateProp = invite.GetType().GetProperty("FromDate");
                    var toDateProp = invite.GetType().GetProperty("ToDate");

                    if (fromDateProp != null && toDateProp != null)
                    {
                        var fromVal = fromDateProp.GetValue(invite);
                        var toVal = toDateProp.GetValue(invite);

                        DateOnly? fromDate = null;
                        DateOnly? toDate = null;

                        // Handle DateOnly and DateTime both types
                        if (fromVal is DateOnly f1)
                            fromDate = f1;
                        else if (fromVal is DateTime f2)
                            fromDate = DateOnly.FromDateTime(f2);

                        if (toVal is DateOnly t1)
                            toDate = t1;
                        else if (toVal is DateTime t2)
                            toDate = DateOnly.FromDateTime(t2);

                        // ✅ Validate FromDate <= ToDate
                        if (fromDate.HasValue && toDate.HasValue && fromDate > toDate)
                        {
                            context.Result = new JsonResult(new
                            {
                                status = false,
                                message = $"Invalid date range: FromDate ({fromDate:yyyy-MM-dd}) cannot be greater than ToDate ({toDate:yyyy-MM-dd}).",
                                statusCode = 422
                            })
                            { StatusCode = 422 };
                            return;
                        }

                        //var diffDays = (toDate - fromDate).TotalDays;
                        //if (diffDays > 14)
                        //{
                        //    context.Result = new JsonResult(new
                        //    {
                        //        status = false,
                        //        message = "Invalid date range. The difference between FromDate and ToDate cannot be more than 14 days.",
                        //        statusCode = 422
                        //    })
                        //    { StatusCode = 422 };
                        //    return;
                        //}

                        // ✅ Validate that range does not exceed 14 days
                        if (fromDate.HasValue && toDate.HasValue)
                        {
                            var diffDays = (toDate.Value.ToDateTime(TimeOnly.MinValue) - fromDate.Value.ToDateTime(TimeOnly.MinValue)).TotalDays;
                            if (diffDays > 14)
                            {
                                context.Result = new JsonResult(new
                                {
                                    status = false,
                                    message = $"Invalid date range: The difference between FromDate ({fromDate:yyyy-MM-dd}) and ToDate ({toDate:yyyy-MM-dd}) cannot exceed 14 days.",
                                    statusCode = 422
                                })
                                { StatusCode = 422 };
                                return;
                            }
                        }







                        // ✅ Leap Year Validation (Safe to add here)
                        //if (fromDate.HasValue)
                        //{
                        //    if (fromDate.Value.Month == 2 && fromDate.Value.Day == 29 && !DateTime.IsLeapYear(fromDate.Value.Year))
                        //    {
                        //        await _logService.InfoAsync("ValidationFailed", "Invalid leap day detected", new
                        //        {
                        //            Field = "FromDate",
                        //            Value = fromDate.Value.ToString("yyyy-MM-dd"),
                        //            Reason = $"{fromDate.Value.Year} is not a leap year",
                        //            TraceId = Guid.NewGuid().ToString(),
                        //            Endpoint = context.HttpContext.Request.Path.Value,
                        //            Timestamp = DateTime.UtcNow
                        //        });

                        //        context.Result = new JsonResult(new
                        //        {
                        //            status = false,
                        //            message = $"Invalid date {fromDate:yyyy-MM-dd} — {fromDate.Value.Year} is not a leap year.",
                        //            statusCode = 422
                        //        })
                        //        { StatusCode = 422 };
                        //        return;
                        //    }
                        //}

                        //if (toDate.HasValue)
                        //{
                        //    if (toDate.Value.Month == 2 && toDate.Value.Day == 29 && !DateTime.IsLeapYear(toDate.Value.Year))
                        //    {
                        //        await _logService.InfoAsync("ValidationFailed", "Invalid leap day detected", new
                        //        {
                        //            Field = "ToDate",
                        //            Value = toDate.Value.ToString("yyyy-MM-dd"),
                        //            Reason = $"{toDate.Value.Year} is not a leap year",
                        //            TraceId = Guid.NewGuid().ToString(),
                        //            Endpoint = context.HttpContext.Request.Path.Value,
                        //            Timestamp = DateTime.UtcNow
                        //        });

                        //        context.Result = new JsonResult(new
                        //        {
                        //            status = false,
                        //            message = $"Invalid date {toDate:yyyy-MM-dd} — {toDate.Value.Year} is not a leap year.",
                        //            statusCode = 422
                        //        })
                        //        { StatusCode = 422 };
                        //        return;
                        //    }
                        //}
































                    }
                }
            }

            // 🔹 Step 1️⃣: Normalize "null" string values → actual null
            foreach (var arg in context.ActionArguments.Values)
            {
                if (arg == null) continue;

                // Convert top-level string properties
                var stringProps = arg.GetType()
                    .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => p.PropertyType == typeof(string));

                foreach (var prop in stringProps)
                {
                    var value = prop.GetValue(arg) as string;
                    if (!string.IsNullOrWhiteSpace(value) &&
                        value.Trim().Equals("null", StringComparison.OrdinalIgnoreCase))
                    {
                        //prop.SetValue(arg, null);


                        // 🔹 Step 1: Prepare all contextual details
                        var traceId = Guid.NewGuid().ToString();
                        

                        // 🔹 Step 1: Deserialize input object nicely (no escaping)
                        var requestObject = arg; // keep original object (not string)
                        var errorMessage = $"Invalid null string detected in property {prop.Name} with value {value}.";

                        // 🔹 Step 2: Build combined log object (no double serialization)
                        var logDetails = new
                        {
                            TraceId = traceId,
                            Endpoint = context.HttpContext.Request.Path.Value,
                            StatusCode = 500,
                            Message = errorMessage,
                            Exception = "Invalid input: null string in string field",
                            RequestPayload = requestObject,  // ✅ object instead of string
                            ExecutionTimeMs = 0,
                            Timestamp = DateTime.UtcNow
                        };

                        // 🔹 Step 3: Store structured info entry
                        await _logService.InfoAsync("ValidationFailed", "Request validation failed", logDetails);


                        // 🔹 Step 5: Return error response to client
                        context.Result = new JsonResult(new
                        {
                            status = false,
                            message = "An unexpected error occurred. Please try again later.",
                            statusCode = 500
                        })
                        { StatusCode = 500 };
                        return;

                    }
                }

                //// Convert string properties inside collections (e.g., Invitations)
                //var listProps = arg.GetType()
                //    .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                //    .Where(p => typeof(System.Collections.IEnumerable).IsAssignableFrom(p.PropertyType)
                //                && p.PropertyType != typeof(string));

                //foreach (var listProp in listProps)
                //{
                //    var list = listProp.GetValue(arg) as System.Collections.IEnumerable;
                //    if (list == null) continue;

                //    foreach (var item in list)
                //    {
                //        if (item == null) continue;

                //        var innerStringProps = item.GetType()
                //            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                //            .Where(p => p.PropertyType == typeof(string));

                //        foreach (var prop in innerStringProps)
                //        {
                //            var value = prop.GetValue(item) as string;
                //            if (!string.IsNullOrWhiteSpace(value) &&
                //                value.Trim().Equals("null", StringComparison.OrdinalIgnoreCase))
                //            {
                //                prop.SetValue(item, null);
                //            }
                //        }
                //    }
                //}
            }




        }

        public void OnActionExecuted(ActionExecutedContext context) { }

        private static string CleanFieldName(string fieldName)
        {
            if (string.IsNullOrWhiteSpace(fieldName))
                return fieldName;

            // Remove array indexers like invitations[0].
            fieldName = Regex.Replace(fieldName, @"\[\d+\]\.", ".");
            if (fieldName.Contains('.'))
                fieldName = fieldName.Split('.').Last();

            return fieldName;
        }
    }
}
