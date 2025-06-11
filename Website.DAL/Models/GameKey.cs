using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Website.DAL.Models
{
    [Index(nameof(ActivationCode), IsUnique = true)]
    public class GameKey
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int KeyId { get; set; }
        [Required]
        [StringLength(32, MinimumLength = 32)]
        [RegularExpression("^[0-9A-F]{32}$")]
        public required string ActivationCode { get; set; }
        public int GameId { get; set; }
        public int? UserId { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public string? TransactionHash { get; set; }

        public Games Game { get; set; }
        public User? User { get; set; }
    }

}
