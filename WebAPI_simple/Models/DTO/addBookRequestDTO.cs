using System.ComponentModel.DataAnnotations;

namespace WebAPI_simple.Models.DTO
{
    public class AddBookRequestDTO
    {
        [Required(ErrorMessage = "Title is required.")]
        [MinLength(10, ErrorMessage = "Title must be at least 10 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; } = string.Empty;

        [Range(0, 5, ErrorMessage = "Rate must be between 0 and 5.")]
        public int? Rate { get; set; }

        public bool IsRead { get; set; }
        public DateTime? DateRead { get; set; }
        public string? Genre { get; set; }
        public string? CoverUrl { get; set; }

        [Required(ErrorMessage = "PublisherID is required.")]
        public int PublisherID { get; set; }

        [Required(ErrorMessage = "At least one author is required.")]
        public List<int> AuthorIds { get; set; } = new();

        public DateTime DateAdded { get; set; } = DateTime.Now;
    }
}
