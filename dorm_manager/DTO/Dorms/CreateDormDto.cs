using System.ComponentModel.DataAnnotations;

namespace dorm_manager.DTO.Dorms
{
    public class CreateDormDto
    {
        [Required]
        public string DormName { get; set; }

    }
}
