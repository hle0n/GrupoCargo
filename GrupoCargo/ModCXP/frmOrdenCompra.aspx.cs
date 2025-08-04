using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Data;
using GrupoCargo.GenaralDao;

namespace GrupoCargo.ModCXP
{
    public partial class frmOrdenCompra : System.Web.UI.Page
    {
        string empresa = "";
        GeneralDAO gendao = new GeneralDAO();
        protected void Page_Load(object sender, EventArgs e)
        {
            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            CargarPropiedades();

            if (RdteFECHA.SelectedDate == null || RdteFECHA.SelectedDate.ToString().Length == 0)
            {
                RdteFECHA.SelectedDate = DateTime.Today.Date;
            }
        }

        private void CargarPropiedades()
        {

            UcGeneralControl.Cargarlista("TERCERO", "TER_RAZONS", "TERCEROS", cboTERCERO);
            UcGeneralControl.Cargarlistapor("DOCUMENTO", "DOCUMENTO", "DOCUMENT", cboDOCUMENTO, "DOCUMENTO", "");

            UcGeneralGrid.contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            UcGeneralControl.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");
        }

        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }
    }
}