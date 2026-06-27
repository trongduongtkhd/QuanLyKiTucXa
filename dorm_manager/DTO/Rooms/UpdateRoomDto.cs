using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace dorm_manager.DTO.Rooms
{
    public class UpdateRoomDto
    {
        [Required]
        public int RoomId { get; set; }

        [Required]
        public string RoomNumber { get; set; }

        [Required]
        public int DormitoryId { get; set; }

        [Required]
        public int Capacity { get; set; }

        [Required]
        public decimal Price { get; set; }
        public List<int> FacilityIds { get; set; }
    }
}
