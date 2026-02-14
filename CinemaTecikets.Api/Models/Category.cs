using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace CinemaTecikets.Api.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage ="Please enter Category Name")]
        [MinLength(5,ErrorMessage = "the Length maust gretter than 5 chracters")]
        [MaxLength(250,ErrorMessage = "the Length maust less than 250 chracters")]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
       
        public List<Movie> Movies { get; set; } 
    }
}
