using System.Collections;
using System.Collections.Generic;

namespace RestaurantChain
{
	public class Restaurant : IEnumerable<Dish>
	{
		private List<Dish> _dishes;

		public string Name { get; private set; }

		public Restaurant(string name)
		{
			this.Name = name;
			this._dishes = new List<Dish>();
		}

		public void AddDish(Dish dish)
		{
			_dishes.Add(dish);
		}

		IEnumerator<Dish> IEnumerable<Dish>.GetEnumerator()
		{
			return _dishes.GetEnumerator();
		}

		public IEnumerator GetEnumerator()
		{
			return _dishes.GetEnumerator();
		}
	}
}
