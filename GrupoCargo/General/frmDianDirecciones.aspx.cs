using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

namespace GrupoCargo.General
{
    public partial class frmDianDirecciones : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
          frm1.Src = ConfigurationManager.AppSettings["rutadirauto"];
        }
    }
}