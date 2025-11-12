using System.Collections.ObjectModel;
using System.Windows.Input;
using PizzaConstructor.Models;
using Microsoft.Maui.Controls;

namespace PizzaConstructor.ViewModels
{
    public class ReceiptViewModel
    {
        public ObservableCollection<PizzaIngredients> SelectedIngredients { get; }
        public decimal TotalPrice { get; }
        public ICommand GoBackCommand { get; }

        public ReceiptViewModel(Orders order)
        {
            SelectedIngredients = new ObservableCollection<PizzaIngredients>(order.SelectedIngredients);
            TotalPrice = order.TotalPrice;

            GoBackCommand = new Command(async () =>
            {
                await Application.Current.MainPage.Navigation.PopAsync();
            });
        }
    }
}
