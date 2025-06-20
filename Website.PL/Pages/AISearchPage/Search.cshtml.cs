using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Website.BLL.Managers;
using Website.BLL.Models;
using Website.DAL.DataModel;

namespace Website.PL.Pages.AISearchPage
{
	[Authorize]
	public class InferenceModel : PageModel
	{
		private readonly InferenceGameBoy _inferenceGameBoy;
		private readonly IAIGameManager _aIGameManager;

		[BindProperty]
		[Required]
		public required IFormFile UploadedImage { get; set; }

		public string PredictionResult { get; private set; }
		public List<GameWithTitle> FallbackPredictions { get; private set; } = new();
		public GameWithTitle? PrimaryPrediction { get; private set; }
		public bool HasError { get; set; } = false;

		public InferenceModel(InferenceGameBoy inferenceGameBoy, IAIGameManager aIGameManager)
		{
			_inferenceGameBoy = inferenceGameBoy;
			_aIGameManager = aIGameManager;
		}
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> OnPostAsync()
		{
			

			if (!ModelState.IsValid)
			{
				
				return Page();
			}

			if (UploadedImage == null || UploadedImage.Length == 0)
			{
				
				return Page();
			}

			

			string tempFile = Path.GetTempFileName();

			try
			{
				using (var stream = new FileStream(tempFile, FileMode.Create))
				{
					await UploadedImage.CopyToAsync(stream);
					
				}

				var predictions = _inferenceGameBoy.SmartPredict(tempFile);
				

				var PredictedGames = await _aIGameManager.GetGamesByTitle(predictions);
				



				if (PredictedGames.Count == 1)
				{
					PrimaryPrediction = PredictedGames[0];
					FallbackPredictions = new List<GameWithTitle>();
					

					var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
					if (int.TryParse(userIdString, out int userId))
					{
						await _aIGameManager.RecordSuccessfulSearch(userId, PrimaryPrediction.Id);
					}

				}
				else
				{
					PrimaryPrediction = null;
					FallbackPredictions = PredictedGames;
					

				}
			}
			catch (IndexOutOfRangeException ex)
			{
				
				HasError = true;
			}
			finally
			{
				if (System.IO.File.Exists(tempFile))
				{
					System.IO.File.Delete(tempFile);
					
				}
			}

			return Page();
		}

	}
}