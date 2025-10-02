
using System.ComponentModel.DataAnnotations;

namespace LibraryMVc.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string? Title { get; set; }

        [Required]
        [StringLength(100)]
        public string Author { get; set; } = string.Empty;

        [Range(1000, 2100)]
        public int PublishedYear { get; set; }

        [StringLength(100)]
        public string? Genre { get; set; }
    }
}
