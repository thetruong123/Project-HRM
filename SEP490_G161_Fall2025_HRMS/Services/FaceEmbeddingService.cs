using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using OpenCvSharp;
using SEP490_G161_Fall2025_HRMS.Interfaces.IServices;

namespace SEP490_G161_Fall2025_HRMS.Services
{
    public class FaceEmbeddingService : IFaceEmbeddingService
    {
        private readonly InferenceSession _session;

        public FaceEmbeddingService()
        {
            var modelPath = Path.Combine(Directory.GetCurrentDirectory(), "Models", "arcface_r100.onnx");
            _session = new InferenceSession(modelPath);

        }

        public float[] GetEmbedding(string imagePath)
        {
            using var img = Cv2.ImRead(imagePath);
            Cv2.CvtColor(img, img, ColorConversionCodes.BGR2RGB);
            Cv2.Resize(img, img, new Size(112, 112));
            img.ConvertTo(img, MatType.CV_32F, 1.0 / 255);

            var input = new DenseTensor<float>(new[] { 1, 112, 112, 3 });
            for (int y = 0; y < 112; y++)
                for (int x = 0; x < 112; x++)
                    for (int c = 0; c < 3; c++)
                        input[0, y, x, c] = img.At<Vec3f>(y, x)[c];

            var inputs = new List<NamedOnnxValue> {
                                    NamedOnnxValue.CreateFromTensor("input_1", input)
                                };
            using var results = _session.Run(inputs);
            return results.First().AsEnumerable<float>().ToArray();
        }
    }
}
