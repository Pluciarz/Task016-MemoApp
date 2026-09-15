using MemoApp.Views;

namespace MemoApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("MemoryPage", typeof(MemoryPage));
        }
    }
}
