namespace Quizapp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(Questionpage1) , typeof(Questionpage1));
            
        }
    }
}
