using System.ComponentModel.DataAnnotations;

namespace PresentationLayer.Models
{
    public class AdminViewModel
    {
        public string Id { get; set; }
        [Required]
        [EmailAddress]
        [StringLength(35)]
        public string EmailId { get; set; }
        [Required]
        [StringLength(15)]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
