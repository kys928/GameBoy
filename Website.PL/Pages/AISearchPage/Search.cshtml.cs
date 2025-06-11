using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Website.BLL.Managers;
using Website.BLL.Models;
using Website.DAL.DataModel;

namespace Website.PL.Pages
{
    public class InferenceModel : PageModel
    {
        private readonly InferenceGameBoy _inferenceGameBoy;
        private readonly AIGameManager _aIGameManager;

        [BindProperty]
        [Required]
        public IFormFile UploadedImage { get; set; }

        public string PredictionResult { get; private set; }
        public List<GameWithTitle> FallbackPredictions { get; private set; } = new();
        public GameWithTitle? PrimaryPrediction { get; private set; }
        public bool HasError { get; set; } = false;

        public InferenceModel(InferenceGameBoy inferenceGameBoy, AIGameManager aIGameManager)
        {
            _inferenceGameBoy = inferenceGameBoy;
            _aIGameManager = aIGameManager;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (UploadedImage == null || UploadedImage.Length == 0)
            {
                return Page();
            }

            string tempFile = Path.GetTempFileName();

            using (var stream = new FileStream(tempFile, FileMode.Create))
            {
                await UploadedImage.CopyToAsync(stream);

            }
            try
            {
                var predictions = _inferenceGameBoy.SmartPredict(tempFile);
                var PredictedGames = await _aIGameManager.GetGamesByTitle(predictions);

                foreach (var game in PredictedGames)
                {
                    Console.WriteLine($"game title: {game.Title} game image{game.Image}");
                }


                if (PredictedGames.Count == 1)
                {
                    // Confident prediction
                    PrimaryPrediction = PredictedGames[0];
                    FallbackPredictions = new List<GameWithTitle>();

                }
                else
                {
                    // Fallback: Top-K predictions
                    PrimaryPrediction = null;
                    FallbackPredictions = PredictedGames;
                }

            }
            catch (IndexOutOfRangeException)
            {
                HasError = true;
            }

            finally
            {
                if (System.IO.File.Exists(tempFile))
                    System.IO.File.Delete(tempFile);
            }

            return Page();
        }
    }
}
