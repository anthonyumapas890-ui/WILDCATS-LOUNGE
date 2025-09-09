using System;
using System.Collections.Generic;
using System.Linq;
using static POINT_OF_SALES.Manager;
using static POINT_OF_SALES.User;
using static System.Console;

namespace POINT_OF_SALES
{
	// Base User Class
	class User
	{

		public string Name { get; set; } = string.Empty;
		public string Username { get; set; } = string.Empty;
		public string Password { get; set; } = string.Empty;

		public User(string name, string username, string password)
		{

			Name = name;
			Username = username;
			Password = password;
		}
		// Represents a staff work session and allowance
		public class StaffRecord
		{
			public string Name { get; set; } = string.Empty;
			public string Role { get; set; } = string.Empty;  // Must be set
			public DateTime TimeIn { get; set; }
			public DateTime TimeOut { get; set; }
			public double Allowance { get; set; }
		}

		public class ReportEntry
		{
			public string BaristaName { get; set; } = "";
			public string DrinkSuggestion { get; set; } = "";
			public string MachineStatus { get; set; } = "";
			public string SupplyReport { get; set; } = "";
			public string OtherNotes { get; set; } = "";
		}

		public static class DailyReports
		{
			public static List<ReportEntry> Reports { get; set; } = new List<ReportEntry>();
		}


		public virtual void DisplayInfo()
		{
			WriteLine($"Name: {Name}, Username: {Username}");
		}
	}

	// Sale and SaleItem classes
	class SaleItem
	{
		public required string Name { get; set; }
		public int Quantity { get; set; }
		public double Price { get; set; }
	}

	class Sale
	{
		public DateTime Date { get; set; }
		public List<SaleItem> Items { get; set; } = new List<SaleItem>();
	}

	// Manager Class
	class Manager : User
	{
		public static class MenuItems
		{
			// Shared dictionary for all drinks/products
			public static Dictionary<string, (string Category, double Price)> coffeeMenu
				= new Dictionary<string, (string Category, double Price)>
			{
            // Coffee
            {"Americano", ("Coffee", 39)},
			{"Spanish Latte", ("Coffee", 49)},
			{"Latte", ("Coffee", 49)},
			{"Cappuccino", ("Coffee", 49)},
			{"Vanilla Latte", ("Coffee", 49)},
			{"Caramel", ("Coffee", 49)},
			{"Hazelnut Latte", ("Coffee", 49)},
			{"Oreo Latte", ("Coffee", 69)},
			{"Mocha Latte", ("Coffee", 69)},

            // Non-coffee
            {"Milky Oreo Chocolate", ("Non-Coffee", 59)},
			{"Strawberry Milk", ("Non-Coffee", 59)},
			{"Blueberry Milk", ("Non-Coffee", 49)},
			{"Green Apple Milk", ("Non-Coffee", 49)},
			{"Mango Milk", ("Non-Coffee", 49)},

            // Matcha
            {"Matcha", ("Matcha", 59)},
			{"Dirty Matcha", ("Matcha", 69)},
			{"Strawberry Matcha", ("Matcha", 69)},
			{"Blueberry Matcha", ("Matcha", 69)},

            // Refreshers
            {"Strawberry Ade", ("Refresher", 39)},
			{"Blueberry Ade", ("Refresher", 39)},
			{"Green Apple Ade", ("Refresher", 39)},
			{"Passion Fruit Ade", ("Refresher", 39)},
			{"Lychee Ade", ("Refresher", 39)},
			{"Lemonade", ("Refresher", 25)},
			{"Iced Tea", ("Refresher", 25)},
			};
		}


		// Shared sales history
		public static List<Sale> salesHistory = new List<Sale>();

		public Manager(string name, string username, string password)
			: base(name, username, password) { }

		public override void DisplayInfo()
		{
			ForegroundColor = ConsoleColor.Green;
			WriteLine("\nManager registered successfully!");
			base.DisplayInfo();
			ResetColor();
		}

		public void Dashboard()
		{
			bool running = true;
			while (running)
			{
				string prompt = @"                                                                      
 _____ _____ _____ _____ _____ _____ _____    _____ _____ _____ _____ 
|     |  _  |   | |  _  |   __|   __| __  |  |     |   __|   | |  |  |
| | | |     | | | |     |  |  |   __|    -|  | | | |   __| | | |  |  |
|_|_|_|__|__|_|___|__|__|_____|_____|__|__|  |_|_|_|_____|_|___|_____|
                                                                      
";
				string[] options = { "Product", "Report", "Sales", "Staff's Allowance", "Back" };
				Menu managerMenu = new Menu(prompt, options);
				int selectedIndex = managerMenu.Run();

				switch (selectedIndex)
				{
					case 0: Product(); break;
					case 1: Report(); break;
					case 2: Sales(); break;
					case 3: Allowance(); break;
					case 4: running = false; break;
				}
			}
		}

		private void Product()
		{
			bool managing = true;
			while (managing)
			{
				string prompt = @" <<< PRODUCT MENU >>> 
";
				string[] options = { "Add Product", "Remove Product", "Back" };
				Menu productMenu = new Menu(prompt, options);
				int selectedIndex = productMenu.Run();

				switch (selectedIndex)
				{
					case 0: AddProduct(); break;       // Add
					case 1: RemoveProduct(); break;    // Remove
					case 2: managing = false; break;   // Back
				}
			}
		}

		private void AddProduct()
		{
			Console.Clear();
			Console.WriteLine(" <<< ADD NEW PRODUCT >>> \n");

			Console.Write("Enter product name: ");
			string? name = Console.ReadLine()?.Trim();
			if (string.IsNullOrWhiteSpace(name))
			{
				Console.WriteLine("Product name cannot be empty.");
				Console.ReadKey(true);
				return;
			}

			Console.Write("Enter category (Coffee / Non-Coffee / Matcha / Refresher): ");
			string? category = Console.ReadLine()?.Trim();
			if (string.IsNullOrWhiteSpace(category))
			{
				Console.WriteLine("Category cannot be empty.");
				Console.ReadKey(true);
				return;
			}

			Console.Write("Enter price: ");
			string? priceInput = Console.ReadLine();
			if (!double.TryParse(priceInput, out double price) || price <= 0)
			{
				Console.WriteLine("Invalid price.");
				Console.ReadKey(true);
				return;
			}

			if (MenuItems.coffeeMenu.ContainsKey(name))
			{
				Console.WriteLine($"Product '{name}' already exists.");
				Console.ReadKey(true);
				return;
			}

			MenuItems.coffeeMenu.Add(name, (category, price));
			Console.WriteLine($"Product '{name}' added successfully.");
			Console.ReadKey(true);
		}

		private void RemoveProduct()
		{
			Console.Clear();
			Console.WriteLine(" <<< REMOVE PRODUCT >>> \n");

			Console.Write("Enter product name to remove: ");
			string? name = Console.ReadLine()?.Trim();
			if (string.IsNullOrWhiteSpace(name))
			{
				Console.WriteLine("Product name cannot be empty.");
				Console.ReadKey(true);
				return;
			}

			if (!MenuItems.coffeeMenu.ContainsKey(name))
			{
				Console.WriteLine($"Product '{name}' does not exist.");
				Console.ReadKey(true);
				return;
			}

			MenuItems.coffeeMenu.Remove(name);
			Console.WriteLine($"Product '{name}' removed successfully.");
			Console.ReadKey(true);
		}

		private void TypeWriter(string text, int totalDurationMs = 6000)
		{
			if (string.IsNullOrEmpty(text)) return;

			int delay = totalDurationMs / text.Length; // spread delay across text
			foreach (char c in text)
			{
				Write(c);
				Thread.Sleep(delay);
			}
			WriteLine();
		}

		private void Report()
		{
			Clear();
			WriteLine(" <<< REPORTS >>> \n");

			if (DailyReports.Reports.Count == 0)
			{
				TypeWriter("No reports submitted yet...", 10); // fast
			}
			else
			{
				for (int i = 0; i < DailyReports.Reports.Count; i++)
				{
					var r = DailyReports.Reports[i];

					TypeWriter($"--- Report #{i + 1} ---", 15);
					TypeWriter($"Barista: {r.BaristaName}", 15);
					TypeWriter($"Suggestions for Drinks: {r.DrinkSuggestion}", 15);
					TypeWriter($"Machine Status: {r.MachineStatus}", 15);
					TypeWriter($"Supplies Report: {r.SupplyReport}", 15);
					TypeWriter($"Other Notes: {r.OtherNotes}", 15);
					WriteLine();
				}
			}

			WriteLine("\nPress any key to return...");
			ReadKey(true);
		}

		public void Sales()
		{
			Clear();
			WriteLine("╔══════════════════════════════╗");
			WriteLine("║       MANAGER SALES REPORT   ║");
			WriteLine("╚══════════════════════════════╝");

			if (salesHistory.Count == 0)
			{
				WriteLine("\nNo sales have been made yet.");
			}
			else
			{
				double grandTotal = 0;

				foreach (var sale in salesHistory)
				{
					WriteLine($"\nDate: {sale.Date}");
					foreach (var item in sale.Items)
					{
						WriteLine($"  {item.Quantity}x {item.Name} - {item.Price * item.Quantity}");
						grandTotal += item.Price * item.Quantity;
					}
					WriteLine("--------------------------------");
				}

				WriteLine($"\nTOTAL SALES: {grandTotal}");
			}

			WriteLine("\nPress any key to return...");
			ReadKey(true);
		}

		private void Allowance()
		{
			Clear();
			WriteLine(" <<< STAFF ALLOWANCE RECORDS >>> \n");

			// Combine barista and cashier records
			List<StaffRecord> allRecords = new List<StaffRecord>();
			allRecords.AddRange(Cashier.staffRecords);   // Cashier records
			allRecords.AddRange(Barista.staffRecords);   // Barista records

			if (allRecords.Count == 0)
			{
				WriteLine("\nNo staff allowance records yet.");
			}
			else
			{
				foreach (var record in allRecords)
				{
					WriteLine("--------------------------------");
					WriteLine($"Staff:      {record.Name}");
					WriteLine($"Role:       {record.Role}");
					WriteLine($"Time-in:    {record.TimeIn:HH:mm:ss}  {record.TimeIn:dd/MM/yyyy}");
					WriteLine($"Time-out:   {record.TimeOut:HH:mm:ss}  {record.TimeOut:dd/MM/yyyy}");

					TimeSpan totalTime = record.TimeOut - record.TimeIn;
					WriteLine($"Total Time: {totalTime.Hours}h {totalTime.Minutes}m");
					WriteLine($"Allowance:  {record.Allowance}");
				}
				WriteLine("--------------------------------");
			}

			WriteLine("\nPress any key to return...");
			ReadKey(true);
		}

	}

	// Barista Class
	class Barista : User
	{
		public Barista(string name, string username, string password)
			: base(name, username, password) { }

		public override void DisplayInfo()
		{
			ForegroundColor = ConsoleColor.Green;
			WriteLine("\nBarista registered successfully!");
			base.DisplayInfo();
			ResetColor();
		}

		public void Dashboard()
		{
			bool running = true;
			while (running)
			{
				string prompt = @"
 _____ _____ _____ _____ _____ _____ _____    _____ _____ _____ _____ 
| __  |  _  | __  |     |   __|_   _|  _  |  |     |   __|   | |  |  |
| __ -|     |    -|-   -|__   | | | |     |  | | | |   __| | | |  |  |
|_____|__|__|__|__|_____|_____| |_| |__|__|  |_|_|_|_____|_|___|_____|
                                                                      
";
				string[] options = { "Report", "Allowance", "Back" };
				Menu baristaMenu = new Menu(prompt, options);
				int selectedIndex = baristaMenu.Run();

				switch (selectedIndex)
				{
					case 0: Report(); break;
					case 1: Allowance(); break;
					case 2: running = false; break;
				}
			}
		}

		private void Report()
		{
			Clear();
			Write("Enter your name: ");
			string baristaName = ReadLine() ?? "Unknown Barista";

			ReportEntry entry = new ReportEntry { BaristaName = baristaName };

			bool writing = true;
			while (writing)
			{
				string prompt = $" <<< BARISTA REPORT MENU ({baristaName}) >>>\nChoose what to add or review:";
				string[] options = {"Suggestions for Drinks", "Machine Status", "Supplies Report", "Other Notes", "View My Report Summary", "Submit & Back"};

				Menu reportMenu = new Menu(prompt, options);
				int selectedIndex = reportMenu.Run();

				switch (selectedIndex)
				{
					case 0:
						Write("\nEnter drink suggestions: ");
						entry.DrinkSuggestion = ReadLine() ?? "";
						break;
					case 1:
						Write("\nEnter machine status: ");
						entry.MachineStatus = ReadLine() ?? "";
						break;
					case 2:
						Write("\nEnter supplies report: ");
						entry.SupplyReport = ReadLine() ?? "";
						break;
					case 3:
						Write("\nEnter other notes: ");
						entry.OtherNotes = ReadLine() ?? "";
						break;
					case 4:
						Clear();
						WriteLine($" <<< REPORT SUMMARY ({baristaName}) >>> \n");
						WriteLine($"Suggestions for Drinks: {entry.DrinkSuggestion}");
						WriteLine($"Machine Status: {entry.MachineStatus}");
						WriteLine($"Supplies Report: {entry.SupplyReport}");
						WriteLine($"Other Notes: {entry.OtherNotes}");
						WriteLine("\nPress any key to go back...");
						ReadKey(true);
						break;
					case 5:
						DailyReports.Reports.Add(entry); // Save to shared list
						writing = false;
						break;
				}
			}
		}

		private DateTime? timeIn;
		private DateTime? timeOut;

		// Static list for all Barista records
		public static List<StaffRecord> staffRecords = new List<StaffRecord>();

		// Remove the duplicate constructor in Barista class
		// DELETE this block from Barista class:
		// public Barista(string name, string username, string password)
		//     : base(name, username, password) { }
		private void Allowance()
		{
			Clear();
			WriteLine(" <<< BARISTA ALLOWANCE >>>");
			WriteLine("Press 'L' to Log in or 'O' to Log out.");

			ConsoleKey key = ReadKey(true).Key;

			if (key == ConsoleKey.L)
			{
				BaristaLogin();
			}
			else if (key == ConsoleKey.O)
			{
				BaristaLogout();
			}
			else
			{
				WriteLine("\nInvalid option. Please press only 'L' or 'O'.");
				ReadKey(true);
			}
		}

		// Call this when BARISTA logs in
		private void BaristaLogin()
		{
			if (timeIn != null)
			{
				WriteLine("You are already logged in.");
				WriteLine($"Time-in was recorded at: {timeIn}");
			}
			else
			{
				timeIn = DateTime.Now;
				WriteLine("Barista logged in successfully!");
				WriteLine($"Time-in recorded at: {timeIn}");
			}
			ReadKey(true);
		}

		// Call this when BARISTA logs out
		private void BaristaLogout()
		{
			if (timeIn == null)
			{
				WriteLine("You did not log in. Cannot calculate allowance.");
				ReadKey(true);
				return;
			}

			timeOut = DateTime.Now;
			TimeSpan totalTime = timeOut.Value - timeIn.Value;
			double allowance = totalTime.TotalHours >= 1 ? totalTime.TotalHours * 25 : 0;

			// Save record
			staffRecords.Add(new StaffRecord
			{
				Name = this.Name,
				TimeIn = timeIn.Value,
				TimeOut = timeOut.Value,
				Allowance = allowance
			});

			WriteLine($"Time-in: {timeIn}");
			WriteLine($"Time-out: {timeOut}");
			WriteLine($"Total Time: {totalTime.Hours}h {totalTime.Minutes}m");
			WriteLine($"Allowance: {allowance:F2}");

			// Reset for next shift
			timeIn = null;
			timeOut = null;

			WriteLine("\nYou are now logged out.");
			ReadKey(true);
		}

	}

	// Cashier Class
	class Cashier : User
	{
		private Dictionary<string, (string Category, double Price)> coffeeMenu = new Dictionary<string, (string, double)>()
		{
			// Coffee
			{"Americano", ("Coffee", 39)},
			{"Spanish Latte", ("Coffee", 49)},
			{"Latte", ("Coffee", 49)},
			{"Cappuccino", ("Coffee", 49)},
			{"Vanilla Latte", ("Coffee", 49)},
			{"Caramel", ("Coffee", 49)},
			{"Hazelnut Latte", ("Coffee", 49)},
			{"Oreo Latte", ("Coffee", 69)},
			{"Mocha Latte", ("Coffee", 69)},

			// Non-coffee
			{"Milky Oreo Chocolate", ("Non-Coffee", 59)},
			{"Strawberry Milk", ("Non-Coffee", 59)},
			{"Blueberry Milk", ("Non-Coffee", 49)},
			{"Green Apple Milk", ("Non-Coffee", 49)},
			{"Mango Milk", ("Non-Coffee", 49)},

			// Matcha Series
			{"Matcha", ("Matcha", 59)},
			{"Dirty Matcha", ("Matcha", 69)},
			{"Strawberry Matcha", ("Matcha", 69)},
			{"Blueberry Matcha", ("Matcha", 69)},

			// Refreshers
			{"Strawberry Ade", ("Refresher", 39)},
			{"Blueberry Ade", ("Refresher", 39)},
			{"Green Apple Ade", ("Refresher", 39)},
			{"Passion Fruit Ade", ("Refresher", 39)},
			{"Lychee Ade", ("Refresher", 39)},
			{"Lemonade", ("Refresher", 25)},
			{"Iced Tea", ("Refresher", 25)}
		};

		private List<string> checkoutList = new List<string>();
		private double totalPrice = 0;

		public Cashier(string name, string username, string password)
			: base(name, username, password) { }

		public override void DisplayInfo()
		{
			ForegroundColor = ConsoleColor.Green;
			WriteLine("\nCashier registered successfully!");
			base.DisplayInfo();
			ResetColor();
		}

		public void Dashboard()
		{
			bool running = true;
			while (running)
			{
				string prompt = @" 
 _____ _____ _____ _____ _____ _____ _____    _____ _____ _____ _____ 
|     |  _  |   __|  |  |     |   __| __  |  |     |   __|   | |  |  |
|   --|     |__   |     |-   -|   __|    -|  | | | |   __| | | |  |  |
|_____|__|__|_____|__|__|_____|_____|__|__|  |_|_|_|_____|_|___|_____|

";
				string[] options = { "View Menu", "Check Out", "Sales", "Allowance", "Back" };
				Menu cashierMenu = new Menu(prompt, options);
				int selectedIndex = cashierMenu.Run();

				switch (selectedIndex)
				{
					case 0: ViewMenu(); break;
					case 1: CheckOut(); break;
					case 2: Sales(); break;
					case 3: Allowance(); break;
					case 4: running = false; break;
				}
			}
		}

		private void ViewMenu()
		{
			bool searching = true;
			while (searching)
			{
				Console.Clear();
				Console.WriteLine(" <<< WILDCATS LOUNGE MENU >>> ");
				Console.Write("\nSearch Coffee/Drink/Category: ");
				string? input = Console.ReadLine();
				string search = (input ?? "").Trim().ToLower();

				// Find matching products
				var matches = MenuItems.coffeeMenu
					.Where(item => item.Key.ToLower().Contains(search) || item.Value.Category.ToLower().Contains(search))
					.ToList();

				if (matches.Count > 0)
				{
					// Build options list for Menu class
					string[] options = matches
						.Select(m => $"{m.Key} ({m.Value.Category}) - {m.Value.Price}")
						.ToArray();

					// Use Menu class (with up/down arrows)
					Menu searchMenu = new Menu("Search Results:", options);
					int selectedIndex = searchMenu.Run();

					// Pick selected product
					var selected = matches[selectedIndex];
					Console.WriteLine($"\nYou selected: {selected.Key} - {selected.Value.Price}");

					// Ask quantity
					Console.Write("How many cups do you want to add? ");
					string? qtyInput = Console.ReadLine();
					if (int.TryParse(qtyInput, out int qty) && qty > 0)
					{
						for (int i = 0; i < qty; i++)
						{
							checkoutList.Add(selected.Key);
						}
						totalPrice += selected.Value.Price * qty;
						Console.WriteLine($"\n Added {qty}x {selected.Key} to checkout.");
					}
					else
					{
						Console.WriteLine("Invalid quantity.");
					}
				}
				else
				{
					Console.WriteLine("No results found.");
				}

				Console.Write("\nAdd more? (yes/no): ");
				string? again = Console.ReadLine()?.ToLower();
				if (again != "yes")
				{
					searching = false;
					CheckOut(); 
				}
			}
		}


		private void CheckOut()
		{
			Clear();
			if (checkoutList.Count == 0)
			{
				WriteLine("Your checkout list is empty!");
				ReadKey(true);
				return;
			}

			WriteLine(" <<< CHECK OUT >>> \n");
			var saleItems = new List<SaleItem>();

			foreach (var item in checkoutList.GroupBy(x => x))
			{
				string drink = item.Key;
				int qty = item.Count();

				if (Manager.MenuItems.coffeeMenu.TryGetValue(drink, out var menuItem))
				{
					double price = menuItem.Price;
					WriteLine($"{qty}x {drink} - {price * qty}");
					saleItems.Add(new SaleItem { Name = drink, Quantity = qty, Price = price });
				}
				else
				{
					WriteLine($"⚠ '{drink}' is not in the menu. Skipping...");
				}
			}

			WriteLine($"\nTotal: {totalPrice}");

			string[] options = { "Proceed to Payment", "Remove Item" };
			Menu CheckOut = new Menu("Choose an option:", options);
			int selectedIndex = CheckOut.Run();

			switch (selectedIndex)
			{
				case 0: Payment(); break;
				case 1: Remove(); break;
			}
		}

		private void Payment()
		{
			Clear();
			WriteLine(" <<< PAYMENT >>> \n");

			if (checkoutList.Count == 0)
			{
				WriteLine("No items to pay for.");
				ReadKey(true);
				return;
			}

			var saleItems = new List<SaleItem>();
			foreach (var item in checkoutList.GroupBy(x => x))
			{
				string drink = item.Key;
				int qty = item.Count();

				if (Manager.MenuItems.coffeeMenu.TryGetValue(drink, out var menuItem))
				{
					double price = menuItem.Price;
					saleItems.Add(new SaleItem { Name = drink, Quantity = qty, Price = price });
					WriteLine($"{qty}x {drink} - {price * qty}");
				}
				else
				{
					WriteLine($"⚠ '{drink}' is not in the menu. Skipping...");
				}
			}

			WriteLine($"\nTotal: {totalPrice}");

			double cashReceived = 0;
			while (true)
			{
				Write("Enter cash received: ");
				string? cashInput = ReadLine();

				if (double.TryParse(cashInput, out cashReceived) && cashReceived >= totalPrice)
					break;
				else
					WriteLine("Invalid amount. Cash must be a valid number and at least equal to the total.");
			}

			double change = cashReceived - totalPrice;

			var sale = new Sale
			{
				Date = DateTime.Now,
				Items = saleItems
			};
			Manager.salesHistory.Add(sale);

			// Receipt
			Clear();
			WriteLine("╔════════════════════════════════╗");
			WriteLine("║        WILDCATS LOUNGE         ║");
			WriteLine("║          SALES RECEIPT         ║");
			WriteLine("╚════════════════════════════════╝");
			WriteLine($"Date: {sale.Date}");
			WriteLine("----------------------------------");

			foreach (var item in sale.Items)
				WriteLine($"{item.Quantity}x {item.Name} - {item.Price * item.Quantity}");

			WriteLine("----------------------------------");
			WriteLine($"TOTAL:        {totalPrice}");
			WriteLine($"CASH GIVEN:   {cashReceived}");
			WriteLine($"CHANGE:       {change}");
			WriteLine("══════════════════════════════════");
			WriteLine("   Thank you for your purchase!");
			WriteLine("══════════════════════════════════");

			checkoutList.Clear();
			totalPrice = 0;

			WriteLine("\nPress any key to return...");
			ReadKey(true);
		}

		private void Remove()
		{
			Clear();
			if (checkoutList.Count == 0)
			{
				WriteLine("No items to remove!");
				ReadKey(true);
				return;
			}

			WriteLine(" <<< REMOVE ITEM >>> \n");

			var grouped = checkoutList.GroupBy(x => x).ToList();
			string[] itemOptions = grouped
				.Select(g =>
				{
					if (coffeeMenu.TryGetValue(g.Key, out var menuItem))
						return $"{g.Count()}x {g.Key} - {menuItem.Price * g.Count()}";
					else
						return $"{g.Count()}x {g.Key} - (price not found)";
				})
				.Append("Back to Checkout")
				.ToArray();

			Menu removeMenu = new Menu("Select an item to remove:", itemOptions);
			int selectedIndex = removeMenu.Run();

			if (selectedIndex == itemOptions.Length - 1) // Back
			{
				CheckOut();
				return;
			}

			var selectedGroup = grouped[selectedIndex];
			string selectedItem = selectedGroup.Key;
			int currentQty = selectedGroup.Count();

			double price = coffeeMenu.TryGetValue(selectedItem, out var menuItemPrice)
				? menuItemPrice.Price
				: 0;

			Write($"\nEnter quantity to remove (1 - {currentQty}): ");
			if (int.TryParse(ReadLine(), out int removeQty) && removeQty > 0 && removeQty <= currentQty)
			{
				for (int i = 0; i < removeQty; i++)
				{
					checkoutList.Remove(selectedItem);
					totalPrice -= price;
				}
				WriteLine($"\nRemoved {removeQty}x {selectedItem}.");
			}
			else
			{
				WriteLine("\nInvalid quantity.");
			}

			WriteLine("\nPress any key to return to Checkout...");
			ReadKey(true);
			CheckOut();
		}

		private void Sales()
		{
			Clear();
			WriteLine("╔══════════════════════════════════╗");
			WriteLine("║          SALES RECORD            ║");
			WriteLine("╚══════════════════════════════════╝");

			if (Manager.salesHistory.Count == 0)
			{
				WriteLine("\nNo sales have been recorded yet.");
			}
			else
			{
				double grandTotal = 0;
				int receiptNo = 1;

				foreach (var sale in Manager.salesHistory)
				{
					WriteLine($"\n========== RECEIPT #{receiptNo} ==========");
					WriteLine($" Date: {sale.Date}");
					WriteLine("--------------------------------");

					double totalPerSale = 0;
					foreach (var item in sale.Items)
					{
						double lineTotal = item.Price * item.Quantity;
						WriteLine($" {item.Quantity}x {item.Name,-20} {lineTotal,6}");
						totalPerSale += lineTotal;
					}

					WriteLine("--------------------------------");
					WriteLine($" Subtotal: {totalPerSale}");
					WriteLine("========== END RECEIPT ==========");

					grandTotal += totalPerSale;
					receiptNo++;
				}

				WriteLine($"\nTOTAL SALES RECORDED: {grandTotal}");
			}

			WriteLine("\n(Sales are automatically submitted to Manager's record)");
			ReadKey(true);
		}
		private DateTime? timeIn;
		private DateTime? timeOut;

		// Static list for all Cashier records
		public static List<StaffRecord> staffRecords = new List<StaffRecord>();

			public void Allowance()
			{
				Console.Clear();
				Console.WriteLine("=== CASHIER ALLOWANCE ===");
				Console.WriteLine("Press 'L' to Log in or 'O' to Log out.");

				ConsoleKey key = Console.ReadKey(true).Key;
				if (key == ConsoleKey.L) CashierLogin();
				else if (key == ConsoleKey.O) CashierLogout();
				else
				{
					Console.WriteLine("\nInvalid option. Press 'L' or 'O'.");
					Console.ReadKey(true);
				}
			}

			private void CashierLogin()
			{
				if (timeIn != null)
				{
					Console.WriteLine("Already logged in at: " + timeIn);
				}
				else
				{
					timeIn = DateTime.Now;
					Console.WriteLine("Logged in at: " + timeIn);
				}
				Console.ReadKey(true);
			}

			private void CashierLogout()
			{
				if (timeIn == null)
				{
					Console.WriteLine("You did not log in.");
					Console.ReadKey(true);
					return;
				}

				timeOut = DateTime.Now;
				TimeSpan totalTime = timeOut.Value - timeIn.Value;
				double allowance = (int)totalTime.TotalHours >= 1 ? (int)totalTime.TotalHours * 25 : 0;

				// Save record
				staffRecords.Add(new StaffRecord
				{
					Name = this.Name,
					Role = "Cashier",
					TimeIn = timeIn.Value,
					TimeOut = timeOut.Value,
					Allowance = allowance
				});

				Console.WriteLine($"Time-in: {timeIn}");
				Console.WriteLine($"Time-out: {timeOut}");
				Console.WriteLine($"Total Time: {totalTime.Hours}h {totalTime.Minutes}m");
				Console.WriteLine($"Allowance: {allowance:F2}");

				timeIn = null;
				timeOut = null;
				Console.WriteLine("\nLogged out.");
				Console.ReadKey(true);
			}
		}
	}