using Autodesk.Revit.DB;
using ModPlusTest.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModPlusTest.Service
{
    internal static class ElementParametersService
    {
        public static List<InternalParameter> Calculate(List<Element> elements, double koeff, int round)
        {
            List<InternalParameter> internalParameters = GetInternalParameters(elements);
            foreach (InternalParameter internalParameter in internalParameters)
            {
                string value = Math.Round(internalParameter.DoubleValue, round).ToString();
                internalParameter.DoubleResultValue = internalParameter.DoubleValue * koeff;
                string resultValue = Math.Round(internalParameter.DoubleResultValue, round).ToString();
                int indexOfCharValue = value.IndexOf(".");
                int indexOfCharResultValue = resultValue.IndexOf(".");
                if (indexOfCharValue != -1)
                {
                    internalParameter.StringValue = value.Substring(0, indexOfCharValue + round + 1);
                }
                else
                {
                    internalParameter.StringValue = value;
                }
                if (indexOfCharResultValue != -1)
                {
                    internalParameter.StringResultValue = resultValue.Substring(0, indexOfCharResultValue + round + 1);
                }
                else
                {
                    internalParameter.StringResultValue = resultValue;
                }
            }
            return internalParameters;
        }

        private static List<InternalParameter> GetInternalParameters(List<Element> elements)
        {
            List<Parameter> parameters = GetDigitalParameters(elements);
            List<InternalParameter> internalParameters = new List<InternalParameter>();
            foreach (Parameter parameter in parameters)
            {
                InternalParameter internalParameter = new InternalParameter(){Name = parameter.Definition.Name, DoubleValue = 0};
                if (parameter.AsDouble() != 0)
                {
                    internalParameter.DoubleValue = parameter.AsDouble();
                }
                if (parameter.AsInteger() != 0)
                {
                    internalParameter.DoubleValue = parameter.AsInteger();
                }
                try
                {
                    ForgeTypeId unitTypeId = parameter.GetUnitTypeId();
                    internalParameter.UnitType = LabelUtils.GetLabelForUnit(unitTypeId);
                    if (internalParameter.UnitType == "Миллиметры")
                    {
                        internalParameter.DoubleValue = internalParameter.DoubleValue * 304.8;
                    }
                }
                catch { }
                if (internalParameters.Where(x => x.Name == internalParameter.Name).Any())
                {
                    internalParameters.Where(x => x.Name == internalParameter.Name).First().DoubleValue += internalParameter.DoubleValue;
                }
                else
                {
                    internalParameters.Add(internalParameter);
                }                                   
            }
            return internalParameters;
        }
        private static List<Parameter> GetDigitalParameters(List<Element> elements)
        {
            List<Parameter> parameters = new List<Parameter>();
            foreach (Element element in elements)
            {
                var elementParameters = GetParameters(element);
                parameters.AddRange(GetParameters(element));
            }
            return parameters;
        }

        private static List<Parameter> GetParameters(Element element)
        {
           List<Parameter> digitalParameters = new List<Parameter>();
           foreach (Parameter parameter in element.Parameters)
            {
                if (parameter.StorageType == StorageType.Double || parameter.StorageType == StorageType.Integer)
                {
                    digitalParameters.Add(parameter);
                }

            }
           return digitalParameters;
        }
    }
}
