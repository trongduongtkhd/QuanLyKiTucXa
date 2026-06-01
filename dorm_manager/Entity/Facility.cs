using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dorm_manager.Entity
{
    public class Facility
    {
        [Key]
        [Column("facility_id")]
        public int facilityId { get; set; }
        [Column("facility_name")]
        public string facilityName { get; set; }
        public ICollection<RoomFacility> RoomFacilities { get; set; }
    }
}
