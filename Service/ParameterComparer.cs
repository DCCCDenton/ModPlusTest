using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModPlusTest.Service
{
    internal class ParameterComparer : IEqualityComparer<Parameter>
    {
        public bool Equals(Parameter x, Parameter y)
        {
            bool equals = x?.Definition.Name == y?.Definition.Name;
            return equals;
        }

        public int GetHashCode(Parameter obj)
        {
            int hash = obj.GetHashCode();
            return hash;
        }
    }
}
