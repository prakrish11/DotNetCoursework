using Journal.Services;

namespace Journal
{
    public partial class App : Application
    {
        public App(DatabaseService db)
        {
            InitializeComponent();

            MainPage = new MainPage();

            // Initialize DB
            Task.Run(async () => await db.InitializeAsync());
        }
    }
}
