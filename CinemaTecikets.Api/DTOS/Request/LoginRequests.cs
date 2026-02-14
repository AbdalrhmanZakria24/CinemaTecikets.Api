using System.ComponentModel.DataAnnotations;

namespace CinemaTecikets.Api.ViewModel
{
    public class LoginRequests
    {
        [Required,Display(Name ="User Name Or Password")]
        public string UsernameOrEmail{ get; set; }=string.Empty;
        [Required,DataType(DataType.Password)]
        public string Password{ get; set; } = string.Empty;
        public bool RememberMe { get; set; }
    }
}
