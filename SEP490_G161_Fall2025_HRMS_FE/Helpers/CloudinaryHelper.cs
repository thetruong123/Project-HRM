namespace SEP490_G161_Fall2025_HRMS_FE.Helpers
{
    public static class CloudinaryHelper
    {
        /// <summary>
        /// Trả về URL thumbnail page 1 của PDF hoặc chính ảnh nếu là ảnh.
        /// </summary>
        /// <param name="credentialUrl">URL gốc từ Cloudinary</param>
        /// <returns>URL thumbnail có thể dùng trong img src</returns>
        public static string GetThumbnailUrl(string? credentialUrl)
        {
            if (string.IsNullOrEmpty(credentialUrl))
                return "/images/file-placeholder.png";

            // PDF: Cloudinary hỗ trợ .pdf[0] để lấy page đầu
            if (credentialUrl.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                // Thêm [0].png để lấy page 1 dưới dạng ảnh
                if (!credentialUrl.EndsWith("[0].png"))
                    return credentialUrl + "[0].png";
            }

            // Word hoặc file khác -> icon
            if (credentialUrl.EndsWith(".docx", StringComparison.OrdinalIgnoreCase))
            {
                return "/images/pdf-icon.png"; // bạn có thể đổi icon riêng
            }

            // Ảnh: giữ nguyên
            return credentialUrl;
        }
    }
}
