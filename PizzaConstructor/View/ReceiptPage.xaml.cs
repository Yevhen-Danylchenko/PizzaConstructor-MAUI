using PizzaConstructor.Models;
using PizzaConstructor.ViewModels;

namespace PizzaConstructor.View
{
    [QueryProperty(nameof(Order), "order")]
    public partial class ReceiptPage : ContentPage
    {
        private Orders _order;

        public Orders Order
        {
            get => _order;
            set
            {
                _order = value;
                BindingContext = new ReceiptViewModel(_order);
            }
        }

        public ReceiptPage()
        {
            InitializeComponent();
        }
    }
}