namespace Dailyupdate
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new MainPage()) { Title = "Dailyupdate" };
            
            // Initialize database on startup
            Task.Run(async () =>
            {
                var scope = Handler?.MauiContext?.Services.CreateScope();
                if (scope != null)
                {
                    var context = scope.ServiceProvider.GetService<Dailyupdate.Data.JournalContext>();
                    if (context != null)
                    {
                        await Dailyupdate.Services.DatabaseInitializer.InitializeAsync(context);
                    }
                }
            });
            
            return window;
        }
    }
}
