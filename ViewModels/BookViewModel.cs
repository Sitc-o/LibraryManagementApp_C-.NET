using System.Collections.ObjectModel;
using System.Windows;
using LibraryManagementApp.Data;
using LibraryManagementApp.Models;
using LibraryManagementApp.Services;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementApp.ViewModels
{
    public class BookViewModel : ObservableObject
    {
        private readonly AiService _aiService;

        // ===================== PROPERTIES =====================
        private ObservableCollection<Book> _books = new();
        public ObservableCollection<Book> Books
        {
            get => _books;
            set => SetProperty(ref _books, value);
        }

        private Book? _selectedBook;
        public Book? SelectedBook
        {
            get => _selectedBook;
            set
            {
                SetProperty(ref _selectedBook, value);
                if (_selectedBook != null)
                {
                    InputTitle = _selectedBook.Title;
                    InputAuthor = _selectedBook.Author;
                    InputCategory = _selectedBook.Category;
                    InputDescription = _selectedBook.Description ?? string.Empty;
                }
            }
        }

        private string _inputTitle = string.Empty;
        public string InputTitle
        {
            get => _inputTitle;
            set => SetProperty(ref _inputTitle, value);
        }

        private string _inputAuthor = string.Empty;
        public string InputAuthor
        {
            get => _inputAuthor;
            set => SetProperty(ref _inputAuthor, value);
        }

        private string _inputCategory = string.Empty;
        public string InputCategory
        {
            get => _inputCategory;
            set => SetProperty(ref _inputCategory, value);
        }

        private string _inputDescription = string.Empty;
        public string InputDescription
        {
            get => _inputDescription;
            set => SetProperty(ref _inputDescription, value);
        }

        private string _statusMessage = "Sẵn sàng.";
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        private bool _isAiLoading = false;
        public bool IsAiLoading
        {
            get => _isAiLoading;
            set => SetProperty(ref _isAiLoading, value);
        }

        // ===================== COMMANDS =====================
        public RelayCommand LoadBooksCommand { get; }
        public RelayCommand AddBookCommand { get; }
        public RelayCommand DeleteBookCommand { get; }
        public RelayCommand ClearFormCommand { get; }
        public RelayCommand SuggestCategoryCommand { get; }
        public RelayCommand SuggestDescriptionCommand { get; }

        // ===================== CONSTRUCTOR =====================
        public BookViewModel()
        {
            _aiService = new AiService();

            LoadBooksCommand = new RelayCommand(_ => LoadBooks());
            AddBookCommand = new RelayCommand(_ => AddBook(), _ => !string.IsNullOrWhiteSpace(InputTitle) && !string.IsNullOrWhiteSpace(InputAuthor));
            DeleteBookCommand = new RelayCommand(_ => DeleteBook(), _ => SelectedBook != null);
            ClearFormCommand = new RelayCommand(_ => ClearForm());
            SuggestCategoryCommand = new RelayCommand(async _ => await SuggestCategoryAsync(), _ => !string.IsNullOrWhiteSpace(InputTitle) && !IsAiLoading);
            SuggestDescriptionCommand = new RelayCommand(async _ => await SuggestDescriptionAsync(), _ => !string.IsNullOrWhiteSpace(InputTitle) && !IsAiLoading);

            LoadBooks();
        }

        // ===================== METHODS =====================
        private void LoadBooks()
        {
            try
            {
                using var db = new LibraryDbContext();
                var books = db.Books.OrderBy(b => b.Title).ToList();
                Books = new ObservableCollection<Book>(books);
                StatusMessage = $"Đã tải {books.Count} sách.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Lỗi tải dữ liệu: {ex.Message}";
            }
        }

        private void AddBook()
        {
            // Validation
            if (string.IsNullOrWhiteSpace(InputTitle))
            {
                MessageBox.Show("Vui lòng nhập Tên sách!", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(InputAuthor))
            {
                MessageBox.Show("Vui lòng nhập Tác giả!", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using var db = new LibraryDbContext();
                var newBook = new Book
                {
                    Title = InputTitle.Trim(),
                    Author = InputAuthor.Trim(),
                    Category = InputCategory.Trim(),
                    Description = InputDescription.Trim(),
                    IsAvailable = true
                };
                db.Books.Add(newBook);
                db.SaveChanges();

                Books.Add(newBook);
                ClearForm();
                StatusMessage = $"Đã thêm sách: \"{newBook.Title}\" thành công!";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm sách: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteBook()
        {
            if (SelectedBook == null) return;

            var result = MessageBox.Show(
                $"Bạn có chắc muốn xóa sách \"{SelectedBook.Title}\"?",
                "Xác nhận xóa",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                using var db = new LibraryDbContext();

                // Kiểm tra xem sách có đang được mượn không
                var activeBorrow = db.BorrowTickets
                    .Any(bt => bt.BookId == SelectedBook.Id && bt.Status == BorrowStatus.Borrowing);

                if (activeBorrow)
                {
                    MessageBox.Show("Không thể xóa! Sách này hiện đang được mượn.", "Không thể xóa", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var bookToDelete = db.Books.Find(SelectedBook.Id);
                if (bookToDelete != null)
                {
                    db.Books.Remove(bookToDelete);
                    db.SaveChanges();
                    Books.Remove(SelectedBook);
                    StatusMessage = $"Đã xóa sách thành công.";
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa sách: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearForm()
        {
            InputTitle = string.Empty;
            InputAuthor = string.Empty;
            InputCategory = string.Empty;
            InputDescription = string.Empty;
            SelectedBook = null;
        }

        private async Task SuggestCategoryAsync()
        {
            if (string.IsNullOrWhiteSpace(InputTitle)) return;

            IsAiLoading = true;
            StatusMessage = "AI đang phân tích tên sách...";

            var suggestedCategory = await _aiService.SuggestCategoryAsync(InputTitle);

            IsAiLoading = false;

            if (!string.IsNullOrEmpty(suggestedCategory) && !suggestedCategory.StartsWith("LỖI"))
            {
                InputCategory = suggestedCategory;
                StatusMessage = $"AI gợi ý thể loại: \"{suggestedCategory}\"";
            }
            else
            {
                StatusMessage = suggestedCategory ?? "AI không phản hồi.";
            }
        }

        private async Task SuggestDescriptionAsync()
        {
            if (string.IsNullOrWhiteSpace(InputTitle)) return;

            IsAiLoading = true;
            StatusMessage = "AI đang viết tóm tắt sách...";

            var suggestedDescription = await _aiService.SummarizeBookAsync(InputTitle);

            IsAiLoading = false;

            if (!string.IsNullOrEmpty(suggestedDescription) && !suggestedDescription.StartsWith("LỖI"))
            {
                InputDescription = suggestedDescription;
                StatusMessage = $"AI đã tóm tắt thành công.";
            }
            else
            {
                StatusMessage = suggestedDescription ?? "AI không phản hồi.";
            }
        }
    }
}
