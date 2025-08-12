namespace Mangellisten
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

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

        private async void OnFoodtruckClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("FoodtruckPage");
        }

        private async void OnChungaClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("ChungaPage");
        }
    }
}
