using System.ComponentModel.DataAnnotations;

namespace dorm_manager.DTO
{
    public class NotificationsDto
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public string Message { get; set; }
        [Required]
        public bool IsRead { get; set; }
        [Required]
        public string Date { get; set; }
    }
}
