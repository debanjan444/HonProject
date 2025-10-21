using System.ComponentModel.DataAnnotations;

namespace PresentationLayer.Models
{
    public class UserDetailViewModel
    {
        
        public int Id { get; set; }
        [Required]
        [StringLength(35)]
        public string FirstName { get; set; }
        [Required]
        [StringLength(35)]
        public string LastName { get; set; }
        [EmailAddress]
        [StringLength(50)]
        public string EmailId { get; set; }
        [Required]
        public string Max_Budget { get; set; }
        [Required]
        [Phone]
        public string Phone { get; set; }
        [Required]
        public string Location { get; set; }
        [Required]
        public string Property_Type { get; set; }
    }
}
