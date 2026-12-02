using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Controls;
using System.Windows.Controls.Ribbon;

namespace RimRat
{
  internal class MainWindowViewModel : INotifyPropertyChanged
  {
    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
      PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    private object? activeModule;
    public object? ActiveModule
    {
      get { return activeModule; }
      set { activeModule = value; OnPropertyChanged(); }
    }

    private object? activeProperties;
    public object? ActiveProperties
    {
      get { return activeProperties; }
      set { activeProperties = value; OnPropertyChanged(); }
    }
  }
}
