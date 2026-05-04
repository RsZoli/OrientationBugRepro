namespace OrientationBugRepro
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        protected override void OnAppearing()
        {
            base.OnAppearing();
#if ANDROID
            var activity = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity;

            activity?.RequestedOrientation = Android.Content.PM.ScreenOrientation.Landscape;
#endif
        }

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;

            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            else
                CounterBtn.Text = $"Clicked {count} times";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }
    }
}
