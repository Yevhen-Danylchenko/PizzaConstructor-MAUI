using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PizzaConstructor.Models;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PizzaConstructor.View;

namespace PizzaConstructor.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<PizzaIngredients> ingredients;

        [ObservableProperty]
        private decimal totalPrice;

        private Orders currentOrder = new();

        public MainViewModel()
        {
            LoadIngredients();
        }

        private void LoadIngredients()
        {
            Ingredients = new ObservableCollection<PizzaIngredients>
            {

                new PizzaIngredients { Id = 1, Name = "Тонке тісто", Category = "Тісто", Price = 50, ImagePath = "dough_rolling.png" },
                new PizzaIngredients { Id = 2, Name = "Товсте тісто", Category = "Тісто", Price = 60, ImagePath = "dough_rolling.png" },
                
                // Соуси
                new PizzaIngredients { Id = 3, Name = "Томатний соус", Category = "Соус", Price = 20, ImagePath = "tomato_sauce.png" },
                new PizzaIngredients { Id = 4, Name = "Вершковий соус", Category = "Соус", Price = 25, ImagePath = "cream.png" },
                
                // М'ясо
                new PizzaIngredients { Id = 5, Name = "Пепероні", Category = "М'ясо", Price = 45, ImagePath = "pepperoni.png" },
                new PizzaIngredients { Id = 6, Name = "Шинка", Category = "М'ясо", Price = 40, ImagePath = "ham.png" },
                new PizzaIngredients { Id = 7, Name = "Курка", Category = "М'ясо", Price = 35, ImagePath = "chicken_leg.png" },
                
                // Овочі
                new PizzaIngredients { Id = 8, Name = "Томати", Category = "Овочі", Price = 15, ImagePath = "tomato.png" },
                new PizzaIngredients { Id = 9, Name = "Гриби", Category = "Овочі", Price = 20, ImagePath = "mushrooms.png" },
                new PizzaIngredients { Id = 10, Name = "Перець", Category = "Овочі", Price = 15, ImagePath = "red_chili_pepper.png" },
                
                // Сир
                new PizzaIngredients { Id = 11, Name = "Моцарела", Category = "Сир", Price = 30, ImagePath = "mozzarella.png" },
                new PizzaIngredients { Id = 12, Name = "Чеддер", Category = "Сир", Price = 35, ImagePath = "cheese.png" },
            };
        }

        [RelayCommand]
        private void ToggleIngredient(PizzaIngredients ingredient)
        {
            ingredient.IsSelected = !ingredient.IsSelected;
            if (ingredient.IsSelected)
            {
                currentOrder.AddIngredient(ingredient);
            }
            else
            {
                currentOrder.RemoveIngredient(ingredient);
            }

            TotalPrice = currentOrder.TotalPrice;
        }

        [RelayCommand]
        private async Task CreateOrder()
        {
            if (currentOrder.SelectedIngredients.Count == 0)
            {
                await Shell.Current.DisplayAlert("Помилка", "Будь ласка, виберіть інгредієнти для замовлення.", "ОК");
                return;
            }

            await Shell.Current.GoToAsync(nameof(ReceiptPage), new Dictionary<string, object>
            {
                { "order", currentOrder   }
            });

        }

        //[RelayCommand]
        //private async Task CreateOrder()
        //{
        //    if (currentOrder.SelectedIngredients.Count == 0)
        //    {
        //        await Shell.Current.DisplayAlert("Помилка", "Будь ласка, виберіть інгредієнти для замовлення.", "ОК");
        //        return;
        //    }

        //    await Shell.Current.GoToAsync(nameof(ReceiptPage), new Dictionary<string, object>
        //    {
        //        { "order", currentOrder }
        //    });
        //}
    }
}
