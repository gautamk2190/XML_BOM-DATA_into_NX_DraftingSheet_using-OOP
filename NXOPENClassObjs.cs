using NXOpen;
using NXOpen.UF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XMLDataImportDrafting
{
    internal class NXOPENClassObjs
    {
        public static Session session = Session.GetSession();
        public static UFSession uFSession = UFSession.GetUFSession();
        public static UI ui = UI.GetUI();

        public static Part workPart = session.Parts.Work;

        public static ListingWindow lw = session.ListingWindow;
        public static LogFile logfile = session.LogFile;

    }
}
