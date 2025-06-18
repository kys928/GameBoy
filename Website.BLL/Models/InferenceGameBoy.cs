using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using System.Drawing;

namespace Website.BLL.Models
{
    public class InferenceGameBoy
    {
        private readonly InferenceSession session;
        private readonly List<string> gameLabels;
        private const float CONFIDENCE_THRESHOLD = 0.003f;
        private const int TOP_K = 5;
        private float[][] allEmbeddings;
        private string[] embeddingPaths;

        public InferenceGameBoy(string modelPath, string embeddingPath, string pathsFile)
        {
            session = new InferenceSession(modelPath);
            gameLabels = LoadLabels(pathsFile);


            for (int i = 0; i < gameLabels.Count; i++)
            {
                Console.WriteLine($"{i}: {gameLabels[i]}");
            }

            allEmbeddings = LoadEmbeddings(embeddingPath);
            embeddingPaths = File.ReadAllLines(pathsFile);
        }

        private List<string> LoadLabels(string pathsFile)
        {
            if (!File.Exists(pathsFile))
            {
                throw new FileNotFoundException($"CSV file not found: {pathsFile}");
            }

            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var uniqueLabels = new List<string>();

            foreach (var line in File.ReadAllLines(pathsFile).Where(line => !string.IsNullOrWhiteSpace(line)))
            {
                string folderName = Path.GetFileName(Path.GetDirectoryName(line));
                string gameName = Normalize(folderName.Replace('_', ' '));

                if (!seen.Contains(gameName))
                {
                    seen.Add(gameName);
                    uniqueLabels.Add(gameName);
                }
            }

            return uniqueLabels;
        }


        private string Normalize(string input)
        {
            return string.Join(" ", input
                .Trim()
                .ToLowerInvariant()
                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
        }


        private float[][] LoadEmbeddings(string path)
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read);
            using var reader = new BinaryReader(stream);


            byte[] headerBytes = reader.ReadBytes(128);
            string header = System.Text.Encoding.ASCII.GetString(headerBytes);


            int shapeStart = header.IndexOf('(') + 1;
            int shapeEnd = header.IndexOf(')');
            string[] shapeParts = header.Substring(shapeStart, shapeEnd - shapeStart).Split(',');

            int rows = int.Parse(shapeParts[0].Trim());
            int cols = int.Parse(shapeParts[1].Trim());

            var embeddings = new float[rows][];
            for (int i = 0; i < rows; i++)
            {
                embeddings[i] = new float[cols];
                for (int j = 0; j < cols; j++)
                {
                    embeddings[i][j] = reader.ReadSingle();
                }
            }
            return embeddings;
        }

        public string GetLabel(int predictedIndex)
        {
            return (predictedIndex >= 0 && predictedIndex < gameLabels.Count) ? gameLabels[predictedIndex] : "Unknown";
        }

        public (int predictedIndex, float[] embedding, float[] logits) Predict(string imagePath)
        {
            var inputTensor = PreprocessImage(imagePath);
            Console.WriteLine($"ONNX Input: {string.Join(", ", inputTensor)}");

            var inputs = new List<NamedOnnxValue>
            {
                NamedOnnxValue.CreateFromTensor("input", inputTensor)
            };


            using var results = session.Run(inputs);

            var outputTensor = results.First(x => x.Name == "logits").AsEnumerable<float>().ToArray();

            var embeddingTensor = results.First(x => x.Name == "embedding").AsEnumerable<float>().ToArray();

            float maxVal = outputTensor.Max();
            var softmax = outputTensor.Select(x => MathF.Exp(x - maxVal)).ToArray();
            float sum = softmax.Sum();
            var probabilities = softmax.Select(x => x / sum).ToArray();
            Console.WriteLine($"Softmax Probabilities: {string.Join(", ", probabilities)}");

            var predictedIndex = Array.IndexOf(probabilities, probabilities.Max());

            return (predictedIndex, embeddingTensor, probabilities);
        }

        private DenseTensor<float> PreprocessImage(string imagePath)
        {
            using var image = new Bitmap(imagePath);
            var resized = new Bitmap(image, new Size(224, 224));


            float[] means = new float[] { 0.485f, 0.456f, 0.406f };
            float[] stds = new float[] { 0.229f, 0.224f, 0.225f };

            float[] imageData = new float[3 * 224 * 224];
            int index = 0;

            for (int y = 0; y < 224; y++)
            {
                for (int x = 0; x < 224; x++)
                {
                    Color pixel = resized.GetPixel(x, y);
                    float r = pixel.R / 255.0f;
                    float g = pixel.G / 255.0f;
                    float b = pixel.B / 255.0f;

                    imageData[index++] = (r - means[0]) / stds[0];
                    imageData[index++] = (g - means[1]) / stds[1];
                    imageData[index++] = (b - means[2]) / stds[2];
                }
            }

            var memory = new Memory<float>(imageData);
            return new DenseTensor<float>(memory, new ReadOnlySpan<int>(new[] { 1, 3, 224, 224 }));

        }

        private float CosineSimilarity(float[] a, float[] b)
        {
            float dot = 0f, normA = 0f, normB = 0f;
            for (int i = 0; i < a.Length; i++)
            {
                dot += a[i] * b[i];
                normA += a[i] * a[i];
                normB += b[i] * b[i];
            }
            return dot / (MathF.Sqrt(normA) * MathF.Sqrt(normB));
        }

        public List<(string path, float score)> ReverseSearch(float[] queryEmbedding)
        {
            return allEmbeddings
                .Select((embedding, i) => (path: embeddingPaths[i], score: CosineSimilarity(queryEmbedding, embedding)))
                .OrderByDescending(x => x.score)
                .Take(TOP_K)
                .ToList();
        }

        public List<string> SmartPredict(string imagePath)
        {
            var (predictedIndex, embedding, probabilities) = Predict(imagePath);
            string predictedLabel = gameLabels[predictedIndex];

            float confidence = probabilities[predictedIndex];
            Console.WriteLine($"Confidence: {confidence}");

            if (confidence >= CONFIDENCE_THRESHOLD)
            {
                return new List<string> { predictedLabel };
            }
            else
            {
                var matches = ReverseSearch(embedding);
                return matches.Select(m => Path.GetFileName(Path.GetDirectoryName(m.path))).Distinct().Take(TOP_K).ToList();
            }
        }
    }
}
