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
		public string Title { get; set; }
		public double? Rating { get; set; }
		public string Genres { get; set; }
		public string Summary { get; set; }
		public string Reviews { get; set; }
		public string Image { get; set; }
		public string? Movies { get; set; }

		public Games() { }

		public Games(int GameId, string title, double rating, string genres, string summary, string reviews, string image, string movies)
		{
			GameID = GameId;
			Title = title;
			Rating = rating;
			Genres = genres;
			Summary = summary;
			Reviews = reviews;
			Image = image;
			Movies = movies;

		}
	}
}
