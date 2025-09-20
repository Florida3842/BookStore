using System.ComponentModel.DataAnnotations;
using WebApplication26.Models;
namespace WebApplication26.ViewModels
{
    public class DetailsViewModel
    {
        [Required]
        public string? Comment {  get; set; }
        public int BookId { get; set; }
        public Book? Book { get; set; }
        public IEnumerable<Comment>? Comments { get; set; }

    }
}
