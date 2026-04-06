using System.ComponentModel.DataAnnotations;
using System.Globalization;
using KnotBackend.shared.Resources;
using Microsoft.Extensions.Localization;

namespace KnotBackend.shared.Validation
{
    /// <summary>
    /// Validation attribute that ensures a date is between a minimum date and today.
    /// </summary>
    public class DateRangeTodayAttribute : ValidationAttribute
    {
        /// <summary>
        /// Minimum allowed date in "yyyy-MM-dd" format.
        /// </summary>
        public string MinimumDate { get; set; }
        
        /// <summary>
        /// Resource key for the validation error message.
        /// </summary>
        public string ErrorResourceName { get; set; } = "DateNotInRange";

        /// <summary>
        /// Resource type that contains validation error messages.
        /// </summary>
        public Type ErrorResourceType { get; set; } = typeof(SharedResource);
        
        /// <summary>
        /// Initializes the attribute with a minimum date.
        /// </summary>
        /// <param name="minimumDate">Minimum allowed date in "yyyy-MM-dd" format.</param>
        public DateRangeTodayAttribute(string minimumDate)
        {
            MinimumDate = minimumDate;
        }
        
        /// <summary>
        /// Initializes the attribute with <see cref="DateTime.MinValue"/> as minimum date.
        /// </summary>
        public DateRangeTodayAttribute() : this(DateTime.MinValue.ToString("yyyy-MM-dd"))
        {
        }

        /// <summary>
        /// Validates that the value is a date in the allowed range.
        /// </summary>
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return ValidationResult.Success;
            }

            if (value is DateTime dateValue)
            {
                DateTime parsedMinDate;
                
                if (string.IsNullOrEmpty(MinimumDate) || !DateTime.TryParseExact(MinimumDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedMinDate))
                {
                    parsedMinDate = DateTime.MinValue;
                }
                
                
                DateTime maxDate = DateTime.Today;
                
                
                if (dateValue.Date >= parsedMinDate.Date && dateValue.Date <= maxDate.Date)
                {
                    return ValidationResult.Success;
                }
                else
                {
                    
                    var localizerFactory = validationContext.GetService(typeof(IStringLocalizerFactory)) as IStringLocalizerFactory;
                    IStringLocalizer localizer = null;

                    if (localizerFactory != null && ErrorResourceType != null)
                    {
                        localizer = localizerFactory.Create(ErrorResourceType);
                    }
                    
                    string errorMessageTemplate = localizer?[ErrorResourceName] ??
                                                  (ErrorMessage ?? "The '{0}' field must be a date between {1} and today.");

                    string finalErrorMessage = string.Format(
                        errorMessageTemplate,
                        validationContext.DisplayName ?? validationContext.MemberName, 
                        parsedMinDate.ToShortDateString() 
                    );

                    return new ValidationResult(finalErrorMessage, new[] { validationContext.MemberName });
                }
            }
            
            return new ValidationResult(ErrorMessage ?? "The field must be a valid date type.");
        }
    }
}