namespace SEP490_G161_Fall2025_HRMS.Interfaces.IServices
{
    public interface IFaceEmbeddingService
    {
        float[] GetEmbedding(string imagePath);

    }
}
