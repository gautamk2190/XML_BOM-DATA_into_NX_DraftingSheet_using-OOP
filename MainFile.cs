using NXOpen;
using NXOpen.UF;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XMLDataDrafting;

namespace XMLDataImportDrafting
{
    
    public class MainFile
    {
        public static void Main(string[] args)
        {
            Stopwatch sw = Stopwatch.StartNew();
            try
            {
                //just call the method only here
                DraftingTableCreation.CreateDraftingSheet();
                BOMPosition();
                
            }
            catch(NXException NX_ex)
            {
                NXOPENClassObjs.logfile.WriteLine(NX_ex.Message);
            }
            catch (Exception ex)
            {
                NXOPENClassObjs.logfile.WriteLine(ex.Message);


            }
            finally
            {
                //time calculation
                sw.Stop();

                //comments
                NXOPENClassObjs.lw.WriteLine($"functionality get completed in {sw.ElapsedMilliseconds/1000}seconds");

                //close the log file
                NXOPENClassObjs.lw.Close();
            }

            /*
            // solid principles document wise with example and share with you/for interview as well
            //Singleton Design Pattern
            //get all the elemnets of csys using NXOPEN using a name
            //from workpart get the CSYS and from it x,y,z datum axis, then the datum plane in structure/class
            */
        }
        public static int GetUnloadOption(string dummy)
        {
            return (int)Session.LibraryUnloadOption.Immediately;
        }

        static void BOMPosition()
        {
            Session.UndoMarkId setUndoMark = NXOPENClassObjs.session.SetUndoMark(Session.MarkVisibility.Visible, "BOM Placement");

            int oldView;
            NXOPENClassObjs.uFSession.Ui.AskCursorView(out oldView);
            NXOPENClassObjs.uFSession.Ui.SetCursorView(0);

            NXOpen.View view;
            Selection.DialogResponse response = NXOPENClassObjs.ui.SelectionManager.SelectScreenPosition("Choose a placement point",
                out view, out Point3d pt3d);


            if (response == Selection.DialogResponse.Pick)
            {
                UIDialog uIDialog = new UIDialog();
                string xmlDfilePath = uIDialog.OpenFileDialogBox();

                DraftingTableCreation.CreateTableFromXml(pt3d, xmlDfilePath);
            }
            else
            {
                NXOPENClassObjs.lw.WriteLine("Selection was cancelled or invalid.");
            }

        }
    }


}
