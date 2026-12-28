using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web.Entities
{
    [Table("Chat")]

    public class Chat
    {
        [Key]
        public int Id { get; set; }

        [Column("Titre")]
        [Required]
        [MaxLength(300)]

        public String Titre { get; set; }

        [Required]
          public DateTime DateCreation { get; set; }
        
    }
}
