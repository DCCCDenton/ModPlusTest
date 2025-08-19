using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ModPlusTest.ViewModels;
using ModPlusTest.View;

namespace ModPlusTest
{
    [Transaction(TransactionMode.Manual)]
    internal class MainCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = commandData.Application.ActiveUIDocument.Document;
            var selectedElements = uidoc.Selection.GetElementIds();          
            var mainViewModel = new MainViewModel(doc, uidoc);
            var mainView = new MainWindow(mainViewModel);
            mainView.Show();
            return Result.Succeeded;
        }
    }
}
