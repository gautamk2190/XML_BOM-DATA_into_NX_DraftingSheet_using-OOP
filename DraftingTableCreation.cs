using NXOpen;
using NXOpen.Annotations;
using NXOpen.Drawings;
using NXOpen.UF;
using NXOpen.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XMLDataImportDrafting;

namespace XMLDataDrafting
{
    internal class DraftingTableCreation
    {

        public static void CreateDraftingSheet()
        {
            NXOPENClassObjs.session.ApplicationSwitchImmediate("UG_APP_DRAFTING");

            DraftingDrawingSheetCollection draftingDrawingSheetCollection = NXOPENClassObjs.workPart.DraftingDrawingSheets;
            DrawingSheetBuilder drawingSheetBuilder = draftingDrawingSheetCollection.CreateDraftingDrawingSheetBuilder(null);

            drawingSheetBuilder.Option = DrawingSheetBuilder.SheetOption.UseTemplate;

            string ugiiRoot = Environment.GetEnvironmentVariable("UGII_BASE_DIR");
            string templateLoc = System.IO.Path.Combine(ugiiRoot, "DRAFTING", "templates", "Drawing-A3-Size-template.prt");

            drawingSheetBuilder.MetricSheetTemplateLocation = templateLoc;
            drawingSheetBuilder.Units = DrawingSheetBuilder.SheetUnits.Metric;
            drawingSheetBuilder.Commit();
            drawingSheetBuilder.Destroy();

        }


        public static void CreateTableFromXml(Point3d point3D, string XMLDataPath)
        {
            try
            {


                NXOPENClassObjs.lw.Open();

                Session.UndoMarkId undoMarkId = NXOPENClassObjs.session.SetUndoMark(Session.MarkVisibility.Visible, "Table Placement");

                TableSectionBuilder tableSectionBuilder = NXOPENClassObjs.workPart.Annotations.TableSections.CreateTableSectionBuilder(null);
                tableSectionBuilder.NumberOfColumns = 7;
                tableSectionBuilder.NumberOfRows = 21;
                tableSectionBuilder.RowHeight = 10;
                tableSectionBuilder.Style.TableSectionStyle.RowHeight = 10;

                //Point3d pt3d = new Point3d(30, 280, 0);
                Point3d pt3d = point3D;
                tableSectionBuilder.Origin.Origin.SetValue(null, null, pt3d);
                tableSectionBuilder.Commit();

                NXObject[] nXObjects = tableSectionBuilder.GetCommittedObjects();

                if (nXObjects == null || nXObjects.Length == 0)
                {
                    NXOPENClassObjs.lw.WriteLine("TableSectionBuilder did not return any committed objects.");
                    return;
                }

                TableSection tableSection = nXObjects[0] as TableSection;

                NXOPENClassObjs.uFSession.Tabnot.AskTabularNoteOfSection(tableSection.Tag, out Tag tabularNote);
                Table table = (Table)NXObjectManager.Get(tabularNote);

                if (table == null)
                {
                    NXOPENClassObjs.lw.WriteLine("Failed to cast committed object to Table.");
                    return;
                }

                tableSectionBuilder.Destroy();

                string[] headers = { "S.No.", "Part Name", "Part Number", "Material", "Quantity", "Description", "Remarks" };

                for (int col = 0; col < headers.Length; col++)
                {
                   XMLDataImport.WriteCell(table, 0, col, headers[col]);
                }

                //string xmlDataPath = @"D:\NX\xml\BOM.xml";
                //List<PartItem> partItems = XMLDataImport.LoadPartsXDoc(xmlDataPath);
                List<PartItem> partItems = XMLDataImport.LoadPartsXDoc(XMLDataPath);
                NXOPENClassObjs.lw.WriteLine($"Total PartItems: {partItems.Count}");
                for (int row = 1; row <= partItems.Count && row < 21; row++)
                {
                    PartItem p = partItems[row - 1];

                    XMLDataImport.WriteCell(table, row, 0, p.SNo);
                    XMLDataImport.WriteCell(table, row, 1, p.PartName);
                    XMLDataImport.WriteCell(table, row, 2, p.PartNumber);
                    XMLDataImport.WriteCell(table, row, 3, p.Material);
                    XMLDataImport.WriteCell(table, row, 4, p.Quantity);
                    XMLDataImport.WriteCell(table, row, 5, p.Description);
                    XMLDataImport.WriteCell(table, row, 6, p.Remark);
                }

            }
            catch (NXException ex)
            {
                string name = NXOPENClassObjs.logfile.FileName.ToString();
                NXOPENClassObjs.lw.WriteLine(name);
                NXOPENClassObjs.logfile.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                NXOPENClassObjs.logfile.WriteLine(ex.Message);
            }
        }

       
    }
}
