using System.Collections.ObjectModel;
using System.Text;
using LibraryManagementApp.Data;
using LibraryManagementApp.Services;

namespace LibraryManagementApp.ViewModels
{
    public class ChatMessage
    {
        public string Role { get; set; } = string.Empty; // "User" hoặc "AI"
        public string Message { get; set; } = string.Empty;
        public string Alignment => Role == "User" ? "Right" : "Left";
        public string Background => Role == "User" ? "#DCF8C6" : "#F1F5F9";
    }

    public class DashboardViewModel : ObservableObject
    {
        private readonly AiService _aiService;

        // ================== STATS PROPERTIES ==================
        private int _totalBooks;
        public int TotalBooks
        {
            get => _totalBooks;
            set => SetProperty(ref _totalBooks, value);
        }

        private int _totalMembers;
        public int TotalMembers
        {
            get => _totalMembers;
            set => SetProperty(ref _totalMembers, value);
        }

        private int _activeBorrowsCount;
        public int ActiveBorrowsCount
        {
            get => _activeBorrowsCount;
            set => SetProperty(ref _activeBorrowsCount, value);
        }

        // ================== CHATBOT PROPERTIES ==================
        private ObservableCollection<ChatMessage> _chatHistory = new();
        public ObservableCollection<ChatMessage> ChatHistory
        {
            get => _chatHistory;
            set => SetProperty(ref _chatHistory, value);
        }

        private string _chatInput = string.Empty;
        public string ChatInput
        {
            get => _chatInput;
            set => SetProperty(ref _chatInput, value);
        }

        private bool _isAiTyping = false;
        public bool IsAiTyping
        {
            get => _isAiTyping;
            set => SetProperty(ref _isAiTyping, value);
        }

        // ================== COMMANDS ==================
        public RelayCommand SendMessageCommand { get; }
        public RelayCommand LoadStatsCommand { get; }

        public DashboardViewModel()
        {
            _aiService = new AiService();

            SendMessageCommand = new RelayCommand(async _ => await SendMessageAsync(), _ => !string.IsNullOrWhiteSpace(ChatInput) && !IsAiTyping);
            LoadStatsCommand = new RelayCommand(_ => LoadStats());

            ChatHistory.Add(new ChatMessage { Role = "AI", Message = "Xin chào! Tôi là trợ lý AI của thư viện. Tôi có thể giúp gì cho bạn?" });

            LoadStats();
        }

        private void LoadStats()
        {
            try
            {
                using var db = new LibraryDbContext();
                TotalBooks = db.Books.Count();
                TotalMembers = db.Members.Count();
                ActiveBorrowsCount = db.BorrowTickets.Count(t => t.Status == Models.BorrowStatus.Borrowing);
            }
            catch
            {
                TotalBooks = 0;
                TotalMembers = 0;
                ActiveBorrowsCount = 0;
            }
        }

        private async Task SendMessageAsync()
        {
            if (string.IsNullOrWhiteSpace(ChatInput)) return;

            var userMsg = ChatInput;
            ChatInput = string.Empty;
            ChatHistory.Add(new ChatMessage { Role = "User", Message = userMsg });

            IsAiTyping = true;

            // RAG context: lấy danh sách sách hiện có
            var libraryContext = GetLibraryContext();

            var aiResponse = await _aiService.ChatbotAsync(userMsg, libraryContext);

            IsAiTyping = false;

            ChatHistory.Add(new ChatMessage { Role = "AI", Message = aiResponse ?? "Xin lỗi, tôi không thể kết nối tới máy chủ AI lúc này." });
        }

        private string GetLibraryContext()
        {
            try
            {
                using var db = new LibraryDbContext();
                var books = db.Books.Select(b => new { b.Title, b.Author, b.Category, b.IsAvailable }).ToList();
                
                var sb = new StringBuilder();
                foreach (var b in books)
                {
                    string status = b.IsAvailable ? "Còn trong kho" : "Đã cho mượn";
                    sb.AppendLine($"- {b.Title} (Tác giả: {b.Author}, Thể loại: {b.Category}) -> {status}");
                }
                return sb.ToString();
            }
            catch
            {
                return "Không thể lấy thông tin thư viện.";
            }
        }
    }
}
