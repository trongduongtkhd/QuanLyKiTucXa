using System.ComponentModel.DataAnnotations;

namespace dorm_manager.DTO.Dorms
{
    public class UpdateDormDto
    {
        [Required]
        public string DormName { get; set; }

    }
}
