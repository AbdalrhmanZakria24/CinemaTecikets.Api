using CinemaTecikets.Api.Models;
using System.ComponentModel.DataAnnotations;

namespace CinemaTecikets.Api.ViewModel
{
    public class CreateMoviesRequest
    {
        [Required(ErrorMessage = "Please enter Movie Name")]
        [MinLength(5, ErrorMessage = "the Length maust gretter than 5 chracters")]
        [MaxLength(250, ErrorMessage = "the Length maust less than 250 chracters")]
        public string Name { get; set; } = string.Empty;
        public string? Title { get; set; }
        [Required]
        public decimal Price { get; set; }
        public bool Status { get; set; }

        public DateTime DateTime { get; set; }

        public IFormFile MainImg { get; set; } = default!;
        public List<IFormFile>? SupImg { get; set; }
        public List<IFormFile>?  Actors { get; set; }
        public int CategoryId { get; set; }
        public int CinemaId { get; set; }

    }
}
