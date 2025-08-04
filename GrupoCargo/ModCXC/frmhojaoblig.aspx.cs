using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Telerik.Web.UI;
using GrupoCargo.GenaralDao;
namespace GrupoCargo.ModLogi
{
    public partial class frmhojaoblig : System.Web.UI.Page
    {
        string empresa = "";
        GeneralDAO gendao = new GeneralDAO();
        protected void Page_Load(object sender, EventArgs e)
        {
            empresa =gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));

            CargarPropiedades();
            if (RDTPFECHA_OBL.SelectedDate == null)
            {
                RDTPFECHA_OBL.SelectedDate = DateTime.Now;
            }

        }

        private void CargarPropiedades()
        {

            UcGeneralControl.Cargarlistapor("COD_CUENTA", "CUE_DESCRI", "CUENTAS", cboCOD_CUENTA, "COD_CUENTA", "");
            UcGeneralControl.Cargarlista("TERCERO", "TER_RAZONS", "TERCEROS", cboTERCERO);
            UcGeneralControl.Cargarlista("LNA", "LINEA", "NOL", "LINEAMAR", cboLNA);
            UcGeneralControl.Cargarlista("CODIGO","CODIGO", "FILE_CAB",  cboFILE_NUM);
            UcGeneralControl.Cargarlista("RCL", "RCL", "RECALADA", cboRCL);
            UcGeneralControl.Cargarlistapor("DOCUMENTO", "DOC_DESCRI", "DOCUMENT", cboDOCUMENTO, "DOCUMENTO", "");
            //UcGeneralControl.Cargarlista("CODIGO", "DESCRIPC", "CIUDAD", cboSUCURSAL);
            UcGeneralControl.Cargarlista("RCL", "RCL", "RECALADA", cboRCL);
            UcGeneralControl.Cargarlista("DOCUMENTO", "DOCUMENTO", "DOCUMENT", cboDOC_FAC);
            UcGeneralControl.Cargarlista("SUCURSAL", "SUCURSAL", "HOJACLIE", cboSUCURSAL,"TERCERO ='"+cboTERCERO.SelectedValue.Trim() + "'");
            UcGeneralControl.Cargarlista("CODIGO", "CIUDAD", "DESCRIPC", "CIUDAD", cboCIUDAD);
            UcGeneralControl.Cargarlista("TIPO_PAGO", "NOM_TIPO", "PAGOS", cboTIPO_PAGO);
            UcGeneralControl.Cargarlista("CEN_UTILID", "CUT_DESCRI", "TABCUTIL", cboCEN_UTILID);
            UcGeneralControl.Cargarlista("SUB_UTILID", "CEN_UTILID", "TABCUTIL", cboSUB_UTILID);
            UcGeneralControl.Cargarlista("CEN_COSTO", "CCO_DESCRI", "TABCCOST", cboCEN_COSTO);
            UcGeneralControl.Cargarlista("SUB_COSTO", "CCO_DESCRI", "TABCCOST", cboSUB_COSTO);
            UcGeneralControl.Cargarlista("COD_ZONA", "DESCRPC", "ZONA", cboZONA);
            UcGeneralControl.Cargarlista("GRUPO_CLIE", "GRUPO_NOMB", "GRUPOCTE", cboGRUPO_CLIE);
            UcGeneralControl.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");
            UcGeneralGrid.contr = (ContentPlaceHolder)Master.FindControl("MainContent");

        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            //UcGeneralControl.CargarControles((ContentPlaceHolder)Master.FindControl("MainContent"));
            //UcGeneralGrid.AddControls();
        }


        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

    }
}
