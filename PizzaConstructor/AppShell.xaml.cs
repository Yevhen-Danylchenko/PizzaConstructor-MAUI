using PizzaConstructor.View;

namespace PizzaConstructor
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(ReceiptPage), typeof(ReceiptPage));
        }
    }
}
