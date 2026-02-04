using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BulkyWeb.Models
{
    public class Category
    {
        // Primary key for the Category table
        [Key] 
        public int Id { get; set; }

        // Name is required and has a maximum length of 30 characters
        [Required] // Ensures the field cannot be empty
        [MaxLength(30)] // Restricts the length to a maximum of 30 characters
         [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "Only alphabets are allowed")]
        [DisplayName("Category Name")] // Sets a display-friendly name for the field
        public string? Name { get; set; }

        // Display Order must be between 1 and 100
        [DisplayName("Display order")] // Sets a display-friendly name
        [Range(1, 100, ErrorMessage = "Display order must be between 1 to 100")] // Enforces range validation with an error message
        public int DisplayOrder { get; set; }
    }
}
