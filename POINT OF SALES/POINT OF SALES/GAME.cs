using System;
using System.Collections.Generic;
using System.Text;
using static System.Console;

namespace POINT_OF_SALES
{
	class Game
	{
		// Removed unused mainMenu field
		// private object mainMenu; ❌ (not used)

		// Store all registered users
		private List<User> users = new List<User>();

		public void Start()
		{
			Title = "Wildcats Lounge!";
			RunMainMenu();
		}

		private void RunMainMenu()
		{
			string prompt = @" 
██╗    ██╗██╗██╗     ██████╗  ██████╗ █████╗ ████████╗███████╗    ██╗      ██████╗ ██╗   ██╗███╗   ██╗ ██████╗ ███████╗
██║    ██║██║██║     ██╔══██╗██╔════╝██╔══██╗╚══██╔══╝██╔════╝    ██║     ██╔═══██╗██║   ██║████╗  ██║██╔════╝ ██╔════╝
██║ █╗ ██║██║██║     ██║  ██║██║     ███████║   ██║   ███████╗    ██║     ██║   ██║██║   ██║██╔██╗ ██║██║  ███╗█████╗  
██║███╗██║██║██║     ██║  ██║██║     ██╔══██║   ██║   ╚════██║    ██║     ██║   ██║██║   ██║██║╚██╗██║██║   ██║██╔══╝  
╚███╔███╔╝██║███████╗██████╔╝╚██████╗██║  ██║   ██║   ███████║    ███████╗╚██████╔╝╚██████╔╝██║ ╚████║╚██████╔╝███████╗
 ╚══╝╚══╝ ╚═╝╚══════╝╚═════╝  ╚═════╝╚═╝  ╚═╝   ╚═╝   ╚══════╝    ╚══════╝ ╚═════╝  ╚═════╝ ╚═╝  ╚═══╝ ╚═════╝ ╚══════╝
                                                                                                                       
Welcome to Wildcats Lounge, We are happy to serve. Service stays Forever
";
			string[] options = { "Register", "LogIn", "Exit" };
			Menu mainMenu = new Menu(prompt, options);
			int selectedIndex = mainMenu.Run();

			switch (selectedIndex)
			{
				case 0:
					RunFirstChoice();
					break;
				case 1:
					LogIn();
					break;
				case 2:
					ExitGame();
					break;
			}
		}

		private void ExitGame()
		{
			WriteLine("\n Press any key to exit...");
			ReadKey(true);
			Environment.Exit(0);
		}

		// LOGIN METHOD
		private void LogIn()
		{
			Clear();
			WriteLine("Please input the details below to Log In: ");

			Write("\nUsername: ");
			string? username = ReadLine();

			Write("Password: ");
			string password = ReadPassword();

			// Null check for username
			if (string.IsNullOrWhiteSpace(username))
			{
				WriteLine("\nUsername cannot be empty!");
				WriteLine("\nPress any key to return to main menu...");
				ReadKey(true);
				RunMainMenu();
				return;
			}

			User? foundUser = users.Find(u => u.Username == username && u.Password == password);

			if (foundUser != null)
			{
				ForegroundColor = ConsoleColor.Green;
				WriteLine($"\n Login successful! Welcome {foundUser.Name} ({foundUser.GetType().Name})");
				ResetColor();

				// Redirect to role-specific dashboard
				if (foundUser is Manager manager)
				{
					manager.Dashboard();
				}
				else if (foundUser is Barista barista)
				{
					barista.Dashboard();
				}
				else if (foundUser is Cashier cashier)
				{
					cashier.Dashboard();
				}
			}
			else
			{
				ForegroundColor = ConsoleColor.Red;
				WriteLine("\nInvalid username or password. Please try again.");
				ResetColor();
			}

			WriteLine("\nPress any key to return to main menu...");
			ReadKey(true);
			RunMainMenu();
		}

		// REGISTER MENU
		private void RunFirstChoice()
		{
			string prompt = (@"Please choose your registration option!
");
			string[] options = { "Manager", "Barista", "Cashier", "Back" };
			Menu InsideMenu = new Menu(prompt, options);
			int selectedIndex = InsideMenu.Run();

			switch (selectedIndex)
			{
				case 0:
					RegisterUser("Manager");
					break;
				case 1:
					RegisterUser("Barista");
					break;
				case 2:
					RegisterUser("Cashier");
					break;
				case 3:
					RunMainMenu();
					break;
			}
		}

		// GENERAL REGISTER FUNCTION
		private void RegisterUser(string role)
		{
			Clear();
			WriteLine($"Please input the details below to register as {role}: ");

			Write("\nName: ");
			string? name = ReadLine();

			Write("Username: ");
			string? username = ReadLine();

			Write("Password: ");
			string password = ReadPassword();

			// Validation
			if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(username))
			{
				WriteLine("\nName and Username cannot be empty!");
				WriteLine("\nPress any key to return to main menu...");
				ReadKey(true);
				RunMainMenu();
				return;
			}

			User? newUser = null;

			if (role == "Manager") newUser = new Manager(name, username, password);
			else if (role == "Barista") newUser = new Barista(name, username, password);
			else if (role == "Cashier") newUser = new Cashier(name, username, password);

			if (newUser != null)
			{
				users.Add(newUser);
				newUser.DisplayInfo();
			}

			WriteLine("\nPress any key to return to main menu...");
			ReadKey(true);
			RunMainMenu();
		}

		private string ReadPassword()
		{
			StringBuilder password = new StringBuilder();
			ConsoleKeyInfo key;

			while (true)
			{
				key = ReadKey(true);

				if (key.Key == ConsoleKey.Enter) break;
				if (key.Key == ConsoleKey.Backspace && password.Length > 0)
				{
					password.Remove(password.Length - 1, 1);
					Write("\b \b");
				}
				else if (!char.IsControl(key.KeyChar))
				{
					password.Append(key.KeyChar);
					Write("*");
				}
			}
			WriteLine();
			return password.ToString();
		}
	}
}
