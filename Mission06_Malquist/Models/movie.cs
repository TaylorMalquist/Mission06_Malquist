using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Mission06_Malquist.Models
{
    public class movie
    {
        [Key]
        [Required]
        public int movieId { get; set; }
        public int? CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }
        [Required(ErrorMessage ="Please Enter a Movie Title")]
        public string Title { get; set; }
        [Required]
        [Range(1888, int.MaxValue, ErrorMessage = "Year must be 1888 or later.")]
        public int Year { get; set; }
        public string? Director { get; set; }
        public string Rating { get; set; }
        [Required(ErrorMessage ="Please Specify if film was edited or not")]
        public bool? Edited { get; set; }
        public string? LentTo { get; set; }
        [Required(ErrorMessage ="Please specify if film was compied to plex or not")]
        public bool CopiedToPlex { get; set; }
        public string? Notes { get; set; }

    }
}
