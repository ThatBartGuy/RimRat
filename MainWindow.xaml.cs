using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
using System.Reflection;
using System.Windows.Media.Animation;
using System.CodeDom;

namespace RimRat
{
  /// <summary>
  /// Interaction logic for MainWindow.xaml
  /// </summary>
  public partial class MainWindow : Window
  {
    public MainWindow()
    {
      InitializeComponent();
      LoadModules();

    }
    private void Submit_Click(object sender, RoutedEventArgs e)
    {
      MessageBox.Show(Output);
    }
    string? Output;
    private void LoadModules()
    {
      String path = String.Join("\\", Directory.GetCurrentDirectory(), "Modules");
      var modulesFolder = Directory.EnumerateDirectories(path);
      //Might need to add another loop here that will check folders until it hits the end of their path
      if (modulesFolder != null)
      {
        foreach (var module in modulesFolder)
        {
          var folder = Directory.EnumerateFiles(module, "*.dll");
          
          if (folder != null)
          {
            Assembly ass = Assembly.LoadFrom(folder.First());
            
            var assTypes = ass.GetTypes();
            foreach (var type in assTypes)
            {
              if (type.GetInterface(nameof(IRatModule)) != null)
              {
                bool created = false;
                Button butt = new Button();
                butt.Content = type.ToString();
                butt.Click += (sender, e) =>
                {
                  if (!created)
                  {
                    Module.Navigate(Activator.CreateInstance(type));
                    created = true;
                  }
                };
                ModulePanel.Children.Add(butt);
              }
            }
          }
          else throw new Exception("No dll");
        }
      }
    }
  }
}
