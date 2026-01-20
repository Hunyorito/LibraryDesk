using LibraryDesk;
using System.Configuration;
using System.Data;
using System.Runtime.InteropServices;
using System.Windows;

namespace librarydeskWpf
{
	/// <summary>
	/// Interaction logic for App.xaml
	/// </summary>
	public partial class App : Application
	{
		protected override void OnStartup(StartupEventArgs e)
		{
			if (e.Args.Any(a => a.Equals("--start")))
			{
				EnsureConsole();
				try
				{
					var star = new Statisztika();
					star.Run();
					//consol meghívás
				}
				catch (Exception ex)
				{
					Console.WriteLine("Hiba");
				}

				Console.WriteLine("Kilépés enter");
				Console.ReadLine();
				Shutdown();
				return;
			}
			base.OnStartup(e);
			var main= new MainWindow();
			main.Show();
		}
		private static void EnsureConsole() {
			if (GetConsoleWindow() == IntPtr.Zero) {
				AllocConsole();
			}
		}
		[DllImport("kernel32.dll")]
		private static extern bool AllocConsole();
		[DllImport("kernel32.dll")]
		private static extern int GetConsoleWindow();
	}

}
