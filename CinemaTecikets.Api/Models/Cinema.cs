using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace CinemaTecikets.Api.Models
{
    public class Cinema
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Please enter Cinema Name")]
        [MinLength(5, ErrorMessage = "the Length maust gretter than 5 chracters")]
        [MaxLength(250, ErrorMessage = "the Length maust less than 250 chracters")]
        public string Name { get; set; }=string.Empty;
        [Required(ErrorMessage = "Please enter Cinema Address")]
        [MinLength(5, ErrorMessage = "the Length maust gretter than 5 chracters")]
        [MaxLength(250, ErrorMessage = "the Length maust less than 250 chracters")]
        public string Address { get; set; } = string.Empty;
        [Required]
        public bool Status { get; set; }
        public int? Rate { get; set; }
        public string Img { get; set; } = string.Empty;
        
        public List<Movie> Movies { get; set; }

    }
}
