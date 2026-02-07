using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceApi.Models
{
    [Table("Users")] 
    public class User
    {
        [Key]
        public required int Id { get; set; } 

        public required string Email { get; set; } 
        
        // This is the NEW column you want to add:
        public required string Role { get; set; } 
    }
}