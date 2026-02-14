using System.ComponentModel.DataAnnotations;

namespace CinemaTecikets.Api.ViewModel
{
    public class ValidateOTPRequest
    {
        [Required]
        public string OTP {  get; set; }=string.Empty;
        
        public string UserId { get; set; } = string.Empty;
    }
}
