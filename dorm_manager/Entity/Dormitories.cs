using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace dorm_manager.Entity
{
    public class Dormitories
    {
        [Key]
        [Column("dormitory_id")]
        public int DormId { get; set; }

        [Column("dormitory_name")]
        public string DormName { get; set; }

        [Column("ImageUrl")]
        public string? ImageUrl { get; set; }

        public ICollection<Room> Rooms { get; set; }
    }
}
