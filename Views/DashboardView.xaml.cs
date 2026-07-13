using System.Collections.Specialized;
using System.Windows.Controls;

namespace LibraryManagementApp.Views
{
    public partial class DashboardView : UserControl
    {
        public DashboardView()
        {
            InitializeComponent();
            
            // Tự động cuộn xuống khi có tin nhắn mới
            if (DataContext is ViewModels.DashboardViewModel viewModel)
            {
                viewModel.ChatHistory.CollectionChanged += (s, e) =>
                {
                    if (e.Action == NotifyCollectionChangedAction.Add)
                    {
                        ChatScrollViewer.ScrollToEnd();
                    }
                };
            }
        }
    }
}
