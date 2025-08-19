using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Events;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Events;
using ModPlusTest.ViewModels;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace ModPlusTest.View
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Document _doc;
        UIDocument _uidoc;
        public MainWindow(MainViewModel mainViewModel)
        {
            InitializeComponent();
            DataContext = mainViewModel;
            _doc = mainViewModel._doc;
            _uidoc = mainViewModel._uidoc;
            _uidoc.Application.ApplicationClosing += OnApplicationClosing;
            _uidoc.Application.Application.DocumentClosed += OnDocumentClosed;
            
        }
        private void OnApplicationClosing(object sender, ApplicationClosingEventArgs e)
        {
            Dispatcher.Invoke(() => this.Close());
        }
        private void OnDocumentClosed(object sender, DocumentClosedEventArgs e)
        {            
            if (_uidoc.Application.Application.Documents.IsEmpty)
            {
                Dispatcher.Invoke(() => this.Close());
            }           
        }
    }
}
