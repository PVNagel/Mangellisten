using Mangellisten;

namespace Mangellisten
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("FoodtruckPage", typeof(FoodtruckPage));
            Routing.RegisterRoute("ChungaPage", typeof(ChungaPage));

        }
    }
}
