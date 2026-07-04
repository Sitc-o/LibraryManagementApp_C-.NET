using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace LibraryManagementApp.Services
{
    public class AiService
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "http://localhost:1234/v1/chat/completions";

        public AiService()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
        }

        /// <summary>
        /// Gửi prompt đến local LLM (LM Studio) và nhận kết quả trả về.
        /// </summary>
        /// <param name="userPrompt">Câu hỏi/lệnh gửi cho AI</param>
        /// <returns>Chuỗi phản hồi từ AI, hoặc null nếu có lỗi</returns>
        public async Task<string?> GetCompletionAsync(string userPrompt)
        {
            var requestBody = new
            {
                model = "local-model",
                messages = new[]
                {
                    new { role = "system", content = "Bạn là hệ thống tự động phân loại sách. Bạn CHỈ được phép trả về DUY NHẤT 1 cụm từ là thể loại sách (ví dụ: Lịch sử, Kinh tế, CNTT). TUYỆT ĐỐI KHÔNG giải thích, KHÔNG lặp lại tên sách, KHÔNG dùng Markdown, KHÔNG dùng tiếng nước ngoài." },
                    new { role = "user", content = userPrompt }
                },
                temperature = 0.0, // Để nhiệt độ = 0 cho model trả lời máy móc và ngắn gọn nhất
                max_tokens = 1000
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PostAsync(ApiUrl, content);
                response.EnsureSuccessStatusCode();

                var responseJson = await response.Content.ReadAsStringAsync();
                var jsonDoc = JsonDocument.Parse(responseJson);

                // Lấy nội dung text từ response
                var messageContent = jsonDoc
                    .RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString()?.Trim();

                if (string.IsNullOrEmpty(messageContent)) return null;

                // --- Xử lý dọn dẹp text nếu AI vẫn ngoan cố nói dài dòng ---
                // 1. Tách theo dòng, lấy dòng đầu tiên có vẻ là thể loại (ngắn gọn)
                var lines = messageContent.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                var category = lines.FirstOrDefault(l => l.Length < 30) ?? lines[0];

                // 2. Bỏ các từ thừa thường gặp và ký tự Markdown (*, ")
                category = category.Replace("Thể loại:", "", StringComparison.OrdinalIgnoreCase)
                                   .Replace("Tên thể loại:", "", StringComparison.OrdinalIgnoreCase)
                                   .Replace("Thể loại", "", StringComparison.OrdinalIgnoreCase)
                                   .Replace("*", "")
                                   .Replace("\"", "")
                                   .Replace("'", "")
                                   .Trim();

                // 3. Xóa các ký tự tiếng Trung, tiếng Nhật... (chỉ giữ chữ cái Latin/Tiếng Việt và dấu cách)
                category = System.Text.RegularExpressions.Regex.Replace(category, @"[^\p{IsBasicLatin}\p{IsLatin-1Supplement}\p{IsLatinExtended-A}\p{IsLatinExtended-B}\p{IsLatinExtendedAdditional}\s]", "").Trim();

                // 4. Cắt bớt nếu vẫn quá dài
                if (category.Length > 25) category = category.Substring(0, 25).Trim();

                // Viết hoa chữ cái đầu tiên cho đẹp
                if (category.Length > 0)
                {
                    category = char.ToUpper(category[0]) + category.Substring(1).ToLower();
                }

                return category;
            }
            catch (HttpRequestException ex)
            {
                return $"LỖI KẾT NỐI AI: {ex.Message}";
            }
            catch (Exception ex)
            {
                return $"LỖI: {ex.Message}";
            }
        }

        /// <summary>
        /// Gợi ý thể loại sách dựa trên tên sách.
        /// </summary>
        /// <param name="bookTitle">Tên sách cần phân loại</param>
        /// <returns>Tên thể loại được AI gợi ý</returns>
        public async Task<string?> SuggestCategoryAsync(string bookTitle)
        {
            var prompt = $"Phân loại sách: \"{bookTitle}\". Chỉ in ra tên thể loại.";
            return await GetCompletionAsync(prompt);
        }
    }
}
