using System.ComponentModel.DataAnnotations;

namespace ConfectioneryApi.Models.Validation
{
    public class DateInRangeAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is DateTime date)
            {
                var now = DateTime.UtcNow;
                return date > now.AddYears(-1) && date < now.AddYears(1);
            }
            return false;
        }
    }
}