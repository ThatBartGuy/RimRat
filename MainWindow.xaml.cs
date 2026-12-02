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
      DataContext = new MainWindowViewModel();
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

            var assName = ass.GetName().Name;
            var dictUri = new Uri($"/{assName};component/Dictionary.xaml", UriKind.Relative);
            Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = dictUri });

            var assTypes = ass.GetTypes();
            foreach (var type in assTypes)
            {
              if (type.GetInterface(nameof(IRatModule)) != null)
              {
                var currentInstance = (Activator.CreateInstance(type) as IRatModule);
                Button butt = new Button();
                butt.Content = currentInstance?.ratName;
                butt.Click += (sender, e) =>
                {
                  if (DataContext is MainWindowViewModel viewModel && currentInstance != null)
                  {
                    viewModel.ActiveModule = currentInstance.ratModule;
                    viewModel.ActiveProperties = currentInstance.ratProperties;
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
