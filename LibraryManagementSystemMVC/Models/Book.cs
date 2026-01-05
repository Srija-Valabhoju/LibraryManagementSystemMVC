using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystemMVC.Models
{
    public class Book
    {

        [Key]
        public int BookId { get; set; }
        [Required,StringLength(49,ErrorMessage ="")]
        public string BookName { get; set; }
        [Required,StringLength(19,ErrorMessage ="")]
        public string Genre { get; set; }
        public bool AvailabilityStatus { get; set; }
    }
}
