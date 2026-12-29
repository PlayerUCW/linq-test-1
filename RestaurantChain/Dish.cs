namespace RestaurantChain
{
	public enum DishType
	{
		Appetizer,
		MainCourse,
		Dessert,
		Beverage,
		Salad
	}

	public class Dish
	{
		public string Name { get; private set; }
		public int PortionWeight { get; private set; }
		public int DailyPortions { get; private set; }
		public DishType DishType { get; private set; }

		public Dish
		(
			string name,
			int portionWeight,
			int dailyPortions,
			DishType dishType
		)
		{
			this.Name = name;
			this.PortionWeight = portionWeight;
			this.DailyPortions = dailyPortions;
			this.DishType = dishType;
		}

		public void Upgrade()
		{
			this.PortionWeight += 50;
			this.DailyPortions += 1;
		}
	}
}
