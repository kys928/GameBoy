using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using System.Drawing;
namespace Website.DAL.Models
{
	public class InferenceGameBoy
	{
		private readonly InferenceSession session;
		private readonly List<string> gameLabels;
		public InferenceGameBoy(string modelPath, string csvPath)
		{
			//string modelFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "models", "resnet2.onnx");
			session = new InferenceSession(modelPath);
			gameLabels = LoadLabelsFromCsv(csvPath);
		}

		private List<string> LoadLabelsFromCsv(string csvPath)
		{
			if (!File.Exists(csvPath))
			{
				throw new FileNotFoundException($"CSV file not found: {csvPath}");
			}

			return File.ReadAllLines(csvPath)
					   .Skip(1) // Skip header if present
					   .Where(line => !string.IsNullOrWhiteSpace(line))
					   .ToList();
		}

		public string GetLabel(int predictedIndex)
		{
			return (predictedIndex >= 0 && predictedIndex < gameLabels.Count) ? gameLabels[predictedIndex] : "Unknown";
		}

		public int Predict(string imagePath)
		{
			var inputTensor = PreprocessImage(imagePath);
			Console.WriteLine($"ONNX Input: {string.Join(", ", inputTensor)}");

			var inputs = new List<NamedOnnxValue>
			{
				NamedOnnxValue.CreateFromTensor("input", inputTensor)
			};

			using var results = session.Run(inputs);
			var outputTensor = results.First().AsEnumerable<float>().ToArray();

			float maxVal = outputTensor.Max();
			var softmax = outputTensor.Select(x => MathF.Exp(x - maxVal)).ToArray();
			float sum = softmax.Sum();
			var probabilities = softmax.Select(x => x / sum).ToArray();
			Console.WriteLine($"Softmax Probabilities: {string.Join(", ", probabilities)}");


			return Array.IndexOf(probabilities, probabilities.Max());
		}

		private DenseTensor<float> PreprocessImage(string imagePath)
		{
			using var image = new Bitmap(imagePath);
			var resized = new Bitmap(image, new Size(224, 224));

			float[] imageData = new float[3 * 224 * 224];
			float means = 0.5f;
			float stds = 0.5f;
			int index = 0;

			for (int y = 0; y < 224; y++)
			{
				for (int x = 0; x < 224; x++)
				{
					Color pixel = resized.GetPixel(x, y);
					//imageData[index++] = (pixel.R / 255.0f - means[0]) / stds[0];
					//imageData[index++] = (pixel.G / 255.0f - means[1]) / stds[1];
					//imageData[index++] = (pixel.B / 255.0f - means[2]) / stds[2];
					//imageData[3 * 224 * 224 + y * 224 + x] = (pixelValue / 255.0f - means) / std;
					float gray = (pixel.R * 0.299f + pixel.G * 0.587f + pixel.B * 0.114f) / 255.0f;
					imageData[index++] = (gray - means) / stds;
					imageData[index++] = (gray - means) / stds;
					imageData[index++] = (gray - means) / stds;
				}
			}
			var memory = new Memory<float>(imageData);
			return new DenseTensor<float>(memory, new ReadOnlySpan<int>(new[] { 1, 3, 224, 224 }));
		}
	}
}
