using System.ComponentModel.DataAnnotations;

namespace dorm_manager.DTO.Facilities
{
    public class UpdateFacilityDto
    {
        [Required]
        public string FacilityName { get; set; }
    }
}
