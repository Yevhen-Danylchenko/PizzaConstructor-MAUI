using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzaConstructor.Models
{
    public class Orders
    {
        public List<PizzaIngredients> SelectedIngredients { get; set; } = new();
        public decimal TotalPrice => SelectedIngredients.Sum(ingredient => ingredient.Price);

        public void AddIngredient(PizzaIngredients ingredient)
        {
            if (!SelectedIngredients.Contains(ingredient))
            {
                SelectedIngredients.Add(ingredient);
            }
        }

        public void RemoveIngredient(PizzaIngredients ingredient)
        {
            if (SelectedIngredients.Contains(ingredient))
            {
                SelectedIngredients.Remove(ingredient);
            }
        }

    }
}
