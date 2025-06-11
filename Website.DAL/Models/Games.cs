using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Website.DAL.Models
{
    public class Games
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Auto-increments GameID
        public int GameID { get; set; }
        [Required]
        public required string Title { get; set; }
        public double? Rating { get; set; }
        public string? Genres { get; set; }
        public string? Summary { get; set; }
        public string? Reviews { get; set; }
        public string? Image { get; set; }
        public string? Movies { get; set; }
        public ICollection<GameKey> Keys { get; set; }
        public ICollection<SearchedGame> SearchEntries { get; set; }

        public Games() { }


    }
}
