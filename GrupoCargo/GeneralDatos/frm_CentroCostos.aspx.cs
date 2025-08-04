using GrupoCargo.GenaralDao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GrupoCargo.GeneralDatos
{
    public partial class frm_CentroCostos : System.Web.UI.Page
    {
        string empresa = "";
        GeneralDAO gendao = new GeneralDAO();
        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));

            if (IsPostBack == false)
            {
                laEmpresa.Value = empresa;
            }
            
        }
    }
}