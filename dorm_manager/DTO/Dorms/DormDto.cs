using System.ComponentModel.DataAnnotations;

namespace dorm_manager.DTO.Dorms
{
    public class DormDto
    {
        [Required]
        public int DormId { get; set; }
        [Required]
        public string DormName { get; set; }
      
        
    }
}
