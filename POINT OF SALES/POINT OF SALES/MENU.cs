using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using static System.Console;


namespace POINT_OF_SALES
{
	class Menu
	{
		private int SelectedIndex;
		private string [] Options;
		private string Prompt;
		public Menu(string prompt, string[] options)
		{
			Prompt = prompt;
			Options = options;
			SelectedIndex = 0;
		}
				public void DisplayOptions()
		{
			WriteLine(Prompt);
			for (int i = 0; i < Options.Length; i++)
			{
				string currentOption = Options[i];
				string prefix;

				if (i == SelectedIndex)
				{
					prefix = "*";
					ForegroundColor = ConsoleColor.Black;
					BackgroundColor = ConsoleColor.White;
				}
				else
				{
					prefix = " ";
					ForegroundColor = ConsoleColor.White;
					BackgroundColor = ConsoleColor.Black;
				}

				WriteLine($"{prefix} << {currentOption} >>");
			}
			ResetColor();
		}
		public int Run()
		{ 
			ConsoleKey keyPressed;
			do
			{
				Clear();
				DisplayOptions();

				ConsoleKeyInfo keyInfo = ReadKey(true);
				keyPressed = keyInfo.Key;

				if (keyPressed == ConsoleKey.UpArrow)
				{
					SelectedIndex--;
					if (SelectedIndex == -1)
					{
						SelectedIndex = Options.Length - 1; // Wrap around to the last option
					}	
				}
				else if (keyPressed == ConsoleKey.DownArrow)
				{
					SelectedIndex++;
					if (SelectedIndex == Options.Length)
					{
						SelectedIndex = 0; // Wrap around to the first option
					}	
				}

			} while (keyPressed != ConsoleKey.Enter);

			return SelectedIndex;
		}
	}
}
