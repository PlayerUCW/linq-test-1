using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.Json;
using System.IO;

namespace RestaurantChain
{
	public partial class FormCatalog : Form
	{
		private string _jsonpath = ".\\data\\restaurants.json";
		private List<Restaurant> _restaurants;

		public FormCatalog()
		{
			InitializeComponent();
			Test();
		}

		private void Test()
		{
			_restaurants = new List<Restaurant>();
			Restaurant a = new Restaurant("Итальянский дворик");
			a.AddDish(new Dish("Брускетта", 150, 30, DishType.Appetizer));
			a.AddDish(new Dish("Цезарь с курицей", 250, 50, DishType.Salad));
			_restaurants.Add(a);
			SaveRestaurants();
		}

		private void LoadRestaurants()
		{
			if (File.Exists(_jsonpath))
			{
				StreamReader sr = new StreamReader(_jsonpath);
				List<Restaurant> loaded = JsonSerializer.Deserialize<List<Restaurant>>(_jsonpath);
				sr.Close();

				if (loaded is null)
				{
					throw new Exception("Restaurants were null, something broke :(");
				}
				_restaurants = loaded;
			}
		}

		private void SaveRestaurants()
		{
			if (File.Exists(_jsonpath))
			{
				StreamWriter sw = new StreamWriter(_jsonpath);
				sw.WriteLine(JsonSerializer.Serialize(_restaurants, new JsonSerializerOptions { WriteIndented = true }));
				sw.Close();
			}
			else
			{
				MessageBox.Show("nooooo");
			}
		}
	}
}
