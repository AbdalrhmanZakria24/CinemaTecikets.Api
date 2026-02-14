using System.ComponentModel.DataAnnotations;

namespace CinemaTecikets.Api.ViewModel
{
    public class FrogetPasswordRequest
    {
        [Required(ErrorMessage ="Enter Your Email Or UserName")]
        public string UserNameOrEmail {  get; set; }=string.Empty;
    }
}
