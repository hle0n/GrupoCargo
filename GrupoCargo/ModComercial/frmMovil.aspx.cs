using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using GrupoCargo.GeneralEntid;
using GrupoCargo.GenaralDao;
namespace GrupoCargo.ModComercial
{
    public partial class frmMovil : System.Web.UI.Page
    {
        GeneralDAO gendao = new GeneralDAO();
        protected void Page_Load(object sender, EventArgs e)
        {
            string empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));

            frm1.Src = ConfigurationManager.AppSettings["rutaMovil" + empresa];
        }
    }
}