using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;

namespace RimRat
{
  public interface IRatModule
  {
    abstract string ratName { get; }
    abstract object ratProperties { get; }
    abstract object ratModule { get; }
  }
}
