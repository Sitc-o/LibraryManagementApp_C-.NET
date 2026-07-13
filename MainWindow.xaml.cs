using System.Windows;
using System.Windows.Media;
using LibraryManagementApp.Views;

namespace LibraryManagementApp;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly BookManagementView _bookView = new();
    private readonly BorrowView _borrowView = new();
    private DashboardView? _dashboardView;

    public MainWindow()
    {
        InitializeComponent();
        // Hiển thị Dashboard mặc định khi vào
        NavigateTo("dashboard");
    }

    private void BtnDashboard_Click(object sender, RoutedEventArgs e)
        => NavigateTo("dashboard");

    private void BtnBooks_Click(object sender, RoutedEventArgs e)
        => NavigateTo("books");

    private void BtnBorrow_Click(object sender, RoutedEventArgs e)
        => NavigateTo("borrow");

    private void NavigateTo(string page)
    {
        // Cập nhật style các nút nav
        BtnBooks.Background = page == "books"
            ? new SolidColorBrush(Color.FromRgb(30, 64, 175))   // #1E40AF
            : new SolidColorBrush(Colors.Transparent);
        BtnBooks.Foreground = page == "books"
            ? new SolidColorBrush(Colors.White)
            : new SolidColorBrush(Color.FromRgb(148, 163, 184)); // #94A3B8

        BtnBorrow.Background = page == "borrow"
            ? new SolidColorBrush(Color.FromRgb(5, 150, 105))   // #059669
            : new SolidColorBrush(Colors.Transparent);
        BtnBorrow.Foreground = page == "borrow"
            ? new SolidColorBrush(Colors.White)
            : new SolidColorBrush(Color.FromRgb(148, 163, 184));

        BtnDashboard.Background = page == "dashboard"
            ? new SolidColorBrush(Color.FromRgb(124, 58, 237))  // #7C3AED (Tím cho AI Dashboard)
            : new SolidColorBrush(Colors.Transparent);
        BtnDashboard.Foreground = page == "dashboard"
            ? new SolidColorBrush(Colors.White)
            : new SolidColorBrush(Color.FromRgb(148, 163, 184));


        // Chuyển nội dung
        if (page == "dashboard")
        {
            _dashboardView ??= new DashboardView();
            MainContent.Content = _dashboardView;
        }
        else if (page == "books")
        {
            MainContent.Content = _bookView;
        }
        else
        {
            MainContent.Content = _borrowView;
        }
    }
}