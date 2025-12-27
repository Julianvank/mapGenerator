using System;
using System.Windows;
using System.Windows.Interop;

namespace MapVisualisation
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            var wnd = new MainWindow
            {
                Title = "MapVisualiser"
            };
            
            if(e.Args.Length == 1)
                Console.Out.WriteLine("Argument: " + e.Args[0]);

            wnd.Show();
        }
        
        
        
    }
    
    
    
}