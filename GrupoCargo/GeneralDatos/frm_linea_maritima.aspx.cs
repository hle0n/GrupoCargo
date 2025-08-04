using GrupoCargo.GenaralDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GrupoCargo.GeneralDatos
{
    public partial class frm_linea_maritima : System.Web.UI.Page
    {
        string empresa = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["empresa"] != null)
            {
                empresa = (string)Session["empresa"];
            }

            if (IsPostBack == false)
            {
                laEmpresa.Value = empresa;
            }
        }
    }
}