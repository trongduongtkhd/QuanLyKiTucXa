using System.ComponentModel.DataAnnotations;

namespace dorm_manager.DTO
{
    public class RegistrationsDto
    {
        [Required]
        public int RegistrationId { get; set; }
        [Required]
        public string StudentName { get; set; }
        [Required]
        public string RoomNumber { get; set; }
        [Required]
        public string Status { get; set; }
    }

    public class CreateRegistrationDto
    {
        [Required]
        public int roomId { get; set; }
    }


}
