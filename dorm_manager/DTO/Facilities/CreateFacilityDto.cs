using System.ComponentModel.DataAnnotations;

namespace dorm_manager.DTO.Facilities
{
    public class CreateFacilityDto
    {
        [Required]
        public string FacilityName { get; set; }
    }
}
