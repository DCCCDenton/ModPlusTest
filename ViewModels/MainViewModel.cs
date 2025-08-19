using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Microsoft.Win32;
using ModPlusTest.Data;
using ModPlusTest.Service;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace ModPlusTest.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public UIDocument _uidoc;
        public Document _doc;
        private int round;
        public int Round
        {
            get { return round; }
            set
            {
                round = value;
                OnPropertyChanged("Round");
            }
        }
        private double koeff;
        public double Koeff
        {
            get { return koeff; }
            set
            {
                if (double.TryParse(value.ToString(), out koeff))
                {
                    koeff = value;
                }                   
                OnPropertyChanged("Koeff");
            }
        }
        public ObservableCollection<InternalParameter> InternalParameters { get; set; } = new ObservableCollection<InternalParameter>();
        public List<Element> Elements { get; set; } = new List<Element>();
        public event PropertyChangedEventHandler PropertyChanged;

        private RelayCommand getResultCommand;
        public RelayCommand GetResultCommand
        {
            get
            {
                return getResultCommand ??
                  (getResultCommand = new RelayCommand(obj =>
                  {
                      var selectedElementsId = _uidoc.Selection.GetElementIds();
                      Elements.Clear();
                      foreach (ElementId elementId in selectedElementsId)
                      {
                          Elements.Add(_doc.GetElement(elementId));
                      }
                      var parameters = ElementParametersService.Calculate(Elements, Koeff, Round);
                      InternalParameters.Clear(); 
                      foreach (var parameter in parameters)
                      {
                          InternalParameters.Add(parameter);
                      }
                  }));
            }
        }

        private RelayCommand increseRoundCommand;
        public RelayCommand IncreseRoundCommand
        {
            get
            {
                return increseRoundCommand ??
                  (increseRoundCommand = new RelayCommand(obj =>
                  {
                     Round = Round + 1;
                  }));
            }
        }

        private RelayCommand decreseRoundCommand;
        public RelayCommand DecreseRoundCommand
        {
            get
            {
                return decreseRoundCommand ??
                  (decreseRoundCommand = new RelayCommand(obj =>
                  {
                      if (Round > 0)
                      Round = Round - 1;
                  }));
            }
        }

        public MainViewModel(Document doc, UIDocument uidoc)
        {
            _doc = doc;
            _uidoc = uidoc;
            var selectedElementsId = uidoc.Selection.GetElementIds();
            foreach (ElementId elementId in selectedElementsId)
            {
                Elements.Add(doc.GetElement(elementId));
            }
            round = 2;
            koeff = 1;
        }

        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}
