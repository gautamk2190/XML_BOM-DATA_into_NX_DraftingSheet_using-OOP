using NXOpen;
using NXOpen.UF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace XMLDataImportDrafting
{
    internal class XMLDataImport
    {
        public static void WriteCell(NXOpen.Annotations.Table table, int rowIndex, int colIndex, string text)
        {
            NXOPENClassObjs.uFSession.Tabnot.AskNthRow(table.Tag, rowIndex, out Tag rowTag);
            NXOPENClassObjs.uFSession.Tabnot.AskNthColumn(table.Tag, colIndex, out Tag colTag);
            NXOPENClassObjs.uFSession.Tabnot.AskCellAtRowCol(rowTag, colTag, out Tag cellTag);
            NXOPENClassObjs.uFSession.Tabnot.SetCellText(cellTag, text ?? "");

        }

        public static List<PartItem> LoadPartsXDoc(string xmlPath)
        {

            XDocument data = XDocument.Load(xmlPath);

            List<PartItem> list = new List<PartItem>();

            foreach (var item in data.Root.Elements("item"))
            {
                list.Add(new PartItem
                {

                    SNo = item.Element("S.no.")?.Value ?? "",
                    PartName = item.Element("PartName")?.Value ?? "",
                    PartNumber = item.Element("PartNumber")?.Value ?? "",
                    Material = item.Element("Material")?.Value ?? "",
                    Quantity = item.Element("Quantity")?.Value ?? "",
                    Description = item.Element("Description")?.Value ?? "",
                    Remark = item.Element("Remark")?.Value ?? "",
                });
            }

            return list;
        }
    }
}

