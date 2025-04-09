using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Website.DAL.Models;

namespace Website.PL.Pages
{
	public class InferenceModel : PageModel
	{
		private readonly InferenceGameBoy _inferenceGameBoy;

		[BindProperty]
		public IFormFile UploadedImage { get; set; }
		public string PredictionResult { get; private set; }

		public InferenceModel(InferenceGameBoy inferenceGameBoy)
		{
			_inferenceGameBoy = inferenceGameBoy;
		}

		public async Task<IActionResult> OnPostAsync()
		{
			if (UploadedImage == null || UploadedImage.Length == 0)
			{
				return Page();
			}

			string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "eval_images", UploadedImage.FileName);
			Directory.CreateDirectory(Path.GetDirectoryName(filePath));

			using (var stream = new FileStream(filePath, FileMode.Create))
			{
				await UploadedImage.CopyToAsync(stream);

			}

			int predictedLabel = _inferenceGameBoy.Predict(filePath);
			PredictionResult = _inferenceGameBoy.GetLabel(predictedLabel);


			return Page();



		}
	}
}
