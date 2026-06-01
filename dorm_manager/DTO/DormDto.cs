using System.ComponentModel.DataAnnotations;

namespace dorm_manager.DTO
{
    public class DormDto
    {
        [Required]
        public int DormId { get; set; }
        [Required]
        public string DormName { get; set; }
        [Required]
        public string? ImageUrl { get; set; }
        
    }
}
