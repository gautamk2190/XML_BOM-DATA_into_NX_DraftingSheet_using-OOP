using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace XMLDataImportDrafting
{
    public class UIDialog
    {
        private OpenFileDialog fileDialog;

        public UIDialog()
        {
            fileDialog = new OpenFileDialog
            {
                Title = "Select XML BOM file",
                Filter = "XML Files (*.xml)|*.xml",
                InitialDirectory = @"D:\NX"
            };
        }

        public string OpenFileDialogBox()
        {
            string xmlDataPath = "";
            DialogResult dialogResult = fileDialog.ShowDialog();
            if (dialogResult == DialogResult.OK)
            {
                xmlDataPath = fileDialog.FileName;
            }

            return xmlDataPath;
        }

        
    }
}
