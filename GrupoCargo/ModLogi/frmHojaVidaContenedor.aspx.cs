using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using GrupoCargo.GenaralDao;
namespace GrupoCargo.ModLogi
{
    public partial class frmHojaVidaContenedor : System.Web.UI.Page
    {
        string empresa = "";
        GeneralDAO gendao = new GeneralDAO();

        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            CargarPropiedades();
        }


        private void CargarPropiedades()
        {
            UcGeneralControl.Cargarlista("CODIGO", "TIPO", "DESCRIP", "TIPCNTR", cboTIPO);
            UcGeneralControl.Cargarlista("LNA", "LINEA", "NOL", "LINEAMAR", cboLINEA);
            UcGeneralControl.Cargarlista("ValorBloq", "BLOQUEAR", "EstadoBloq", "Tbl_EstadoGen", cboBLOQUEAR);
            UcGeneralGrid.contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            UcGeneralControl.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");

        }

        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

    }
}