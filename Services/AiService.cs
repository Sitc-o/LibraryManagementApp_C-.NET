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
        public async Task<string?> GetCompletionAsync(string systemPrompt, string userPrompt, float temperature = 0.3f, bool isCategoryMode = false)
        {
            var requestBody = new
            {
                model = "local-model",
                messages = new[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user", content = userPrompt }
                },
                temperature = temperature, 
                max_tokens = 1000
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PostAsync(ApiUrl, content);
                if (!response.IsSuccessStatusCode)
                {
                    var errorResponse = await response.Content.ReadAsStringAsync();
                    return $"LỖI KẾT NỐI AI: {(int)response.StatusCode} {response.ReasonPhrase}\nChi tiết: {errorResponse}";
                }

                var responseJson = await response.Content.ReadAsStringAsync();
                var jsonDoc = JsonDocument.Parse(responseJson);

                var messageContent = jsonDoc
                    .RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString()?.Trim();

                if (string.IsNullOrEmpty(messageContent)) return null;

                // Lọc bỏ phần reasoning của các model như DeepSeek R1 / Phi-4-reasoning
                if (messageContent.Contains("</think>"))
                {
                    var parts = messageContent.Split(new string[] { "</think>" }, StringSplitOptions.None);
                    if (parts.Length > 1) messageContent = parts.Last().Trim();
                }

                if (!isCategoryMode)
                {
                    return messageContent;
                }

                // --- Xử lý dọn dẹp text nếu là Category Mode ---
                var lines = messageContent.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                var category = lines.FirstOrDefault(l => l.Length < 30) ?? lines[0];

                category = category.Replace("Thể loại:", "", StringComparison.OrdinalIgnoreCase)
                                   .Replace("Tên thể loại:", "", StringComparison.OrdinalIgnoreCase)
                                   .Replace("Thể loại", "", StringComparison.OrdinalIgnoreCase)
                                   .Replace("Phân loại:", "", StringComparison.OrdinalIgnoreCase)
                                   .Replace("Phân loại", "", StringComparison.OrdinalIgnoreCase)
                                   .Replace("*", "")
                                   .Replace("\"", "")
                                   .Replace("'", "")
                                   .Replace("Đầu ra:", "", StringComparison.OrdinalIgnoreCase)
                                   .Trim();

                // Lọc giữ lại chữ cái và khoảng trắng
                category = System.Text.RegularExpressions.Regex.Replace(category, @"[^\p{L}\s]", "").Trim();

                if (category.Length > 25) category = category.Substring(0, 25).Trim();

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
            var systemPrompt = @"Bạn là hệ thống tự động phân loại sách.
Nhiệm vụ: In ra DUY NHẤT 1 cụm từ là thể loại sách.
KHÔNG giải thích. KHÔNG lặp lại tên sách. KHÔNG dùng Markdown.
Ví dụ 1:
Đầu vào: Lập trình C# cơ bản
Đầu ra: CNTT
Ví dụ 2:
Đầu vào: Lịch sử loài người
Đầu ra: Lịch sử";
            var userPrompt = $"Đầu vào: {bookTitle}\nĐầu ra:";
            return await GetCompletionAsync(systemPrompt, userPrompt, temperature: 0.1f, isCategoryMode: true);
        }

        public async Task<string?> SummarizeBookAsync(string bookTitle)
        {
            var systemPrompt = @"Bạn là một thủ thư chuyên nghiệp.
Nhiệm vụ: Viết một đoạn văn tóm tắt ngắn gọn (2-3 câu) về nội dung cuốn sách được yêu cầu.
Quy tắc:
- Chỉ trả lời bằng tiếng Việt.
- Chỉ in ra nội dung tóm tắt, không viết thêm các tiêu đề như 'Chi tiết tóm lược', 'MỘT ĐOẠN VĂN', 'Tóm tắt:'.
- Nếu không biết cuốn sách, hãy dự đoán nội dung dựa vào tên sách.";
            var userPrompt = $"Tóm tắt sách: \"{bookTitle}\"";
            
            var result = await GetCompletionAsync(systemPrompt, userPrompt, temperature: 0.1f, isCategoryMode: false);
            if (!string.IsNullOrEmpty(result))
            {
                // Dọn dẹp Markdown rác nếu model vẫn cố tình xuất ra
                result = result.Replace("**", "")
                               .Replace("*", "")
                               .Replace("###", "")
                               .Replace("Tóm Tắt Của Sách", "", StringComparison.OrdinalIgnoreCase)
                               .Replace("Tóm tắt:", "", StringComparison.OrdinalIgnoreCase)
                               .Replace("Tóm tắt", "", StringComparison.OrdinalIgnoreCase)
                               .Replace("Kết luận:", "", StringComparison.OrdinalIgnoreCase);
                               
                // Cắt bỏ phần giới thiệu dư thừa của một số model như "Dưới đây là..."
                var lines = result.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                var validLines = lines.Where(l => !l.Contains("Dưới đây là") && !l.Contains("Tất nhiên") && !l.Contains("Chắc chắn")).ToList();
                result = string.Join(" ", validLines).Trim();

                if (result.StartsWith("\"") && result.EndsWith("\""))
                {
                    result = result.Trim('"');
                }
            }
            return result?.Trim();
        }

        public async Task<string?> AnalyzeReviewAsync(string review)
        {
            var systemPrompt = "Bạn là hệ thống phân tích tình trạng sách. Dựa vào nhận xét của người dùng khi trả sách, hãy phân loại tình trạng sách thành 1 trong 3 nhãn sau: Tốt, Bình thường, Hỏng. CHỈ in ra 1 từ tương ứng.";
            var userPrompt = $"Nhận xét: \"{review}\"";
            var result = await GetCompletionAsync(systemPrompt, userPrompt, temperature: 0.1f, isCategoryMode: false);
            
            // Xóa bớt khoảng trắng hoặc chấm câu thừa
            if (!string.IsNullOrEmpty(result))
            {
                result = result.Replace(".", "").Trim();
                // Phân loại thô nếu AI trả lời dài
                if (result.Contains("Tốt", StringComparison.OrdinalIgnoreCase)) return "Tốt";
                if (result.Contains("Hỏng", StringComparison.OrdinalIgnoreCase)) return "Hỏng";
                if (result.Contains("Bình thường", StringComparison.OrdinalIgnoreCase)) return "Bình thường";
            }
            return "Bình thường";
        }

        public async Task<string?> ChatbotAsync(string userMessage, string libraryContext)
        {
            var systemPrompt = $@"Bạn là AI Assistant thông minh của thư viện.
DƯỚI ĐÂY LÀ DANH SÁCH CÁC CUỐN SÁCH DUY NHẤT CÓ TRONG THƯ VIỆN HIỆN TẠI:
{libraryContext}

YÊU CẦU NGHIÊM NGẶT:
1. Nếu người dùng hỏi về sách, bạn CHỈ ĐƯỢC PHÉP giới thiệu các cuốn sách CÓ TRONG DANH SÁCH TRÊN.
2. Nếu người dùng hỏi về một chủ đề/sách KHÔNG CÓ TRONG DANH SÁCH TRÊN, TUYỆT ĐỐI KHÔNG ĐƯỢC BỊA RA. Hãy trả lời: 'Hiện tại thư viện không có cuốn sách này, nhưng bạn có thể tham khảo...' và chỉ liệt kê sách CÓ TRONG DANH SÁCH.
3. Hãy trả lời ngắn gọn, lịch sự (khoảng 3-5 câu), 100% bằng tiếng Việt.";

            return await GetCompletionAsync(systemPrompt, userMessage, temperature: 0.3f, isCategoryMode: false);
        }
    }
}
