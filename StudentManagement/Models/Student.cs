using System.ComponentModel.DataAnnotations;
using System.Net;

namespace StudentManagement.Models
{
    public class Student
    {

        
      
            [Required] // Validation: must have a value
            public int Id { get; init; }

            [Required]
            [StringLength(50, ErrorMessage = "Name cannot exceed 50 characters")]
            public string Name { get; init; }

            [Range(5, 100, ErrorMessage = "Age must be between 5 and 100")]
            public int Age { get; init; }

            [Required]
            [StringLength(10)]
            public string Grade { get; init; }

            // Optional: Struct for address
            public Address? Address { get; set; }
    }

  
    public struct Address
    {
        public string City { get; init; }
        public string Country { get; init; }
    }
}
