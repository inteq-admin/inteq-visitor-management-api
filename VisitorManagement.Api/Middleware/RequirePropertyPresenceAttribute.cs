using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace VisitorManagement.Api.Middleware
{
    [AttributeUsage(AttributeTargets.Property)]
    public class RequirePropertyPresenceAttribute : ValidationAttribute
    {
        public RequirePropertyPresenceAttribute()
        {
            ErrorMessage = "Invalid request format. Missing required fields: {0}";
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            // If the model binder didn't bind this property at all (property not present in JSON)
            PropertyInfo prop = validationContext.ObjectType.GetProperty(validationContext.MemberName);
            if (prop == null) return ValidationResult.Success;

            bool isPropertyBound = validationContext.ObjectInstance
                .GetType()
                .GetProperty(validationContext.MemberName)
                .GetValue(validationContext.ObjectInstance, null) != null;

            // If value is null and the property was not present in the JSON body
            if (value == null && !isPropertyBound)
            {
                return new ValidationResult(string.Format(ErrorMessage, validationContext.MemberName));
            }

            return ValidationResult.Success;
        }
    }
}
