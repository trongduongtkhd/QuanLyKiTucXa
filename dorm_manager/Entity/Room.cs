using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dorm_manager.Entity
{
    public class Room
    {
        [Key]
        [Column("room_id")]
        public int RoomId { get; set; }

        [Column("room_number")]
        public string RoomNumber { get; set; }

        [Column("dormitory_id")]
        public int DormitoryId { get; set; }

        [ForeignKey("DormitoryId")]
        public Dormitories Dormitories { get; set; }

        [Column("capacity")]
        public int Capacity { get; set; }
        [Column("current_occupancy")]
        public int CurrentOccupancy { get; set; }

        [Column("room_status")]
        public string Status { get; set; }

        [Column("price")]
        public decimal Price { get; set; }

        public ICollection<Student> Students { get; set; }
        public ICollection<RoomFacility> RoomFacilities { get; set; }
    }
}
