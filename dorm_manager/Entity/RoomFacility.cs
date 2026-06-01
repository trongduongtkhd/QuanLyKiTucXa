using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dorm_manager.Entity
{
    public class RoomFacility
    {
        [Key]
        [Column("room_id")]
        public int roomId { get; set; }
        [Key]
        [Column("facility_id")]
        public int facilityId { get; set; }
        public Room Room { get; set; }
        public Facility Facility { get; set; }
    }
}
