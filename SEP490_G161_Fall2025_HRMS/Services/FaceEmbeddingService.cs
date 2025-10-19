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
            var gray = new Mat();
            Cv2.CvtColor(img, gray, ColorConversionCodes.BGR2GRAY);

            // Dò khuôn mặt
            var cascadePath = Path.Combine(Directory.GetCurrentDirectory(), "Models", "haarcascade_frontalface_default.xml");
            var faceDetector = new CascadeClassifier(cascadePath);
            var faces = faceDetector.DetectMultiScale(gray, 1.1, 4);

            if (faces.Length == 0)
                throw new Exception("Không phát hiện khuôn mặt");

            // Cắt vùng mặt đầu tiên
            var faceRect = faces[0];
            var face = new Mat(img, faceRect);
            Cv2.Resize(face, face, new Size(112, 112));
            Cv2.CvtColor(face, face, ColorConversionCodes.BGR2RGB);
            face.ConvertTo(face, MatType.CV_32F, 1.0 / 255);

            // Chuyển sang tensor
            var input = new DenseTensor<float>(new[] { 1, 112, 112, 3 });
            for (int y = 0; y < 112; y++)
                for (int x = 0; x < 112; x++)
                    for (int c = 0; c < 3; c++)
                        input[0, y, x, c] = face.At<Vec3f>(y, x)[c];

            var inputs = new List<NamedOnnxValue> {
                            NamedOnnxValue.CreateFromTensor("input_1", input)
                        };

            using var results = _session.Run(inputs);
            return results.First().AsEnumerable<float>().ToArray();
        }
    }
}
