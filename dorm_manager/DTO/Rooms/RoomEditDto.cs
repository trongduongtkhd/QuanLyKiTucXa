using System.Collections.Generic;

namespace dorm_manager.DTO.Rooms
{
    public class RoomEditDto
    {
        public int RoomId { get; set; }

        public string RoomNumber { get; set; }

        public int DormitoryId { get; set; }

        public int Capacity { get; set; }

        public decimal Price { get; set; }

        public List<int> FacilityIds { get; set; }
    }
}
