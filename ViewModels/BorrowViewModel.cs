using System.Collections.ObjectModel;
using System.Windows;
using LibraryManagementApp.Data;
using LibraryManagementApp.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementApp.ViewModels
{
    public class BorrowViewModel : ObservableObject
    {
        // Factory để tạo DbContext (hỗ trợ DI / testability)
        private readonly Func<LibraryDbContext> _contextFactory;

        // ===================== PROPERTIES =====================
        private string _studentCode = string.Empty;
        public string StudentCode
        {
            get => _studentCode;
            set => SetProperty(ref _studentCode, value);
        }

        private string _bookId = string.Empty;
        public string BookId
        {
            get => _bookId;
            set => SetProperty(ref _bookId, value);
        }

        private string _returnBookId = string.Empty;
        public string ReturnBookId
        {
            get => _returnBookId;
            set => SetProperty(ref _returnBookId, value);
        }

        private string _statusMessage = "Nhập thông tin để mượn/trả sách.";
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        private ObservableCollection<BorrowTicket> _activeBorrows = new();
        public ObservableCollection<BorrowTicket> ActiveBorrows
        {
            get => _activeBorrows;
            set => SetProperty(ref _activeBorrows, value);
        }

        // ===================== COMMANDS =====================
        public RelayCommand BorrowBookCommand { get; }
        public RelayCommand ReturnBookCommand { get; }
        public RelayCommand LoadActiveBorrowsCommand { get; }

        // ===================== CONSTRUCTORS =====================

        /// <summary>Constructor cho production - tự tạo DbContext mới mỗi lần dùng</summary>
        public BorrowViewModel() : this(() => new LibraryDbContext()) { }

        /// <summary>Constructor cho Unit Test - nhận factory function trả về DbContext</summary>
        public BorrowViewModel(Func<LibraryDbContext> contextFactory)
        {
            _contextFactory = contextFactory;

            BorrowBookCommand = new RelayCommand(
                _ => BorrowBook(),
                _ => !string.IsNullOrWhiteSpace(StudentCode) && !string.IsNullOrWhiteSpace(BookId));

            ReturnBookCommand = new RelayCommand(
                _ => ReturnBook(),
                _ => !string.IsNullOrWhiteSpace(ReturnBookId));

            LoadActiveBorrowsCommand = new RelayCommand(_ => LoadActiveBorrows());

            LoadActiveBorrows();
        }

        // ===================== METHODS =====================

        /// <summary>
        /// Logic mượn sách: kiểm tra IsAvailable trước khi tạo BorrowTicket
        /// </summary>
        public void BorrowBook()
        {
            // --- Validation ---
            if (string.IsNullOrWhiteSpace(StudentCode))
            {
                ShowMessage("Vui lòng nhập Mã Sinh Viên!", "Thiếu thông tin");
                return;
            }
            if (!int.TryParse(BookId, out int parsedBookId))
            {
                ShowMessage("Mã Sách phải là số nguyên hợp lệ!", "Sai định dạng");
                return;
            }

            try
            {
                using var db = _contextFactory();

                // Tìm sinh viên
                var member = db.Members.FirstOrDefault(m => m.StudentCode == StudentCode.Trim());
                if (member == null)
                {
                    StatusMessage = $"Không tìm thấy sinh viên \"{StudentCode}\"";
                    ShowMessage($"Không tìm thấy sinh viên với mã \"{StudentCode}\"!", "Không tìm thấy");
                    return;
                }

                // Tìm sách
                var book = db.Books.Find(parsedBookId);
                if (book == null)
                {
                    StatusMessage = $"Không tìm thấy sách ID={parsedBookId}";
                    ShowMessage($"Không tìm thấy sách với ID = {parsedBookId}!", "Không tìm thấy");
                    return;
                }

                // Kiểm tra sách có sẵn không
                if (!book.IsAvailable)
                {
                    StatusMessage = $"Sách \"{book.Title}\" đang được mượn.";
                    ShowMessage($"Sách \"{book.Title}\" hiện đang được mượn!\nVui lòng chọn sách khác.", "Sách không có sẵn");
                    return;
                }

                // Tạo phiếu mượn
                var ticket = new BorrowTicket
                {
                    BookId = book.Id,
                    MemberId = member.Id,
                    BorrowDate = DateTime.Now,
                    Status = BorrowStatus.Borrowing
                };

                // Cập nhật trạng thái sách
                book.IsAvailable = false;

                db.BorrowTickets.Add(ticket);
                db.SaveChanges();

                StatusMessage = $"Mượn thành công! \"{book.Title}\" → {member.Name} ({member.StudentCode})";
                ShowMessage($"Mượn sách thành công!\n\nSách: {book.Title}\nSinh viên: {member.Name}\nNgày mượn: {ticket.BorrowDate:dd/MM/yyyy HH:mm}", "Thành công");

                StudentCode = string.Empty;
                BookId = string.Empty;
                LoadActiveBorrows();
            }
            catch (Exception ex)
            {
                ShowMessage($"Lỗi hệ thống: {ex.Message}", "Lỗi");
            }
        }

        /// <summary>
        /// Logic trả sách: cập nhật trạng thái BorrowTicket và mở lại sách
        /// </summary>
        public void ReturnBook()
        {
            if (!int.TryParse(ReturnBookId, out int parsedBookId))
            {
                ShowMessage("Mã Sách phải là số nguyên hợp lệ!", "Sai định dạng");
                return;
            }

            try
            {
                using var db = _contextFactory();

                var ticket = db.BorrowTickets
                    .Include(bt => bt.Book)
                    .Include(bt => bt.Member)
                    .FirstOrDefault(bt => bt.BookId == parsedBookId && bt.Status == BorrowStatus.Borrowing);

                if (ticket == null)
                {
                    ShowMessage($"Không tìm thấy phiếu mượn cho sách ID = {parsedBookId}.", "Không tìm thấy");
                    return;
                }

                ticket.ReturnDate = DateTime.Now;
                ticket.Status = BorrowStatus.Returned;
                if (ticket.Book != null) ticket.Book.IsAvailable = true;

                db.SaveChanges();

                StatusMessage = $"Trả sách thành công: \"{ticket.Book?.Title}\" ← {ticket.Member?.Name}";
                ShowMessage($"Trả sách thành công!\n\nSách: {ticket.Book?.Title}\nSinh viên: {ticket.Member?.Name}\nNgày trả: {ticket.ReturnDate:dd/MM/yyyy HH:mm}", "Thành công");

                ReturnBookId = string.Empty;
                LoadActiveBorrows();
            }
            catch (Exception ex)
            {
                ShowMessage($"Lỗi hệ thống: {ex.Message}", "Lỗi");
            }
        }

        private void LoadActiveBorrows()
        {
            try
            {
                using var db = _contextFactory();
                var borrows = db.BorrowTickets
                    .Include(bt => bt.Book)
                    .Include(bt => bt.Member)
                    .Where(bt => bt.Status == BorrowStatus.Borrowing)
                    .OrderByDescending(bt => bt.BorrowDate)
                    .ToList();
                ActiveBorrows = new ObservableCollection<BorrowTicket>(borrows);
            }
            catch (Exception ex)
            {
                StatusMessage = $"Lỗi tải dữ liệu: {ex.Message}";
            }
        }

        /// <summary>
        /// Wrapper cho MessageBox - tách ra để dễ test (không bị block UI trong test)
        /// </summary>
        protected virtual void ShowMessage(string message, string title)
        {
            // Chỉ hiện MessageBox khi chạy thật (có UI thread)
            if (Application.Current != null)
                MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
