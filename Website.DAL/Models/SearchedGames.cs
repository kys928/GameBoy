using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Website.DAL.Models
{
    public class SearchedGame
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SearchId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int GameId { get; set; }

        [Required]
        public DateTime SearchDate { get; set; }

        // Navigation Properties
        public User User { get; set; }
        public Games Game { get; set; }
    }
}
