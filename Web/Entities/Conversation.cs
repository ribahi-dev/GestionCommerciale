using System.ComponentModel.DataAnnotations;

namespace Web.Entities
{
    public class Conversation
    {
        public int Id { get; set; }

        public int ChatId { get; set; }
        public Chat Chat { get; set; } = null!;

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        [Required]
        [MaxLength(2000)]
        public string Contenu { get; set; } = string.Empty;

        public DateTime DateCreation { get; set; }
    }
}
