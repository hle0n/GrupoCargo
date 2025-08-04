using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using GrupoCargo.GenaralDao;
namespace GrupoCargo.ModCXP
{
    public partial class frmhojaobligcxp : System.Web.UI.Page
    {
        string empresa = "";
        GeneralDAO gendao = new GeneralDAO();
        protected void Page_Load(object sender, EventArgs e)
        {
            gendao = new GeneralDAO();
            empresa = gendao.DesEncriptarQurEmp(Convert.ToString(Request.QueryString["EMPRESA"].Replace("'", "")));
            CargarPropiedades();
        }

        private void CargarPropiedades()
        {
            UcGeneralControl2.Cargarlistapor("COD_CUENTA", "CUE_DESCRI", "CUENTAS", cboCOD_CUENTA, "COD_CUENTA", "");
            UcGeneralControl2.Cargarlista("TERCERO", "TER_RAZONS", "TERCEROS", cboTERCERO);
            UcGeneralControl2.Cargarlista("LNA", "LINEA", "NOL", "LINEAMAR", cboLNA);
            UcGeneralControl2.Cargarlista("CODIGO", "CODIGO", "FILE_CAB", cboFILE_NUM);
            UcGeneralControl2.Cargarlista("RCL", "RCL", "RECALADA", cboRCL);
            UcGeneralControl2.Cargarlistapor("DOCUMENTO", "DOC_DESCRI", "DOCUMENT", cboDOCUMENTO, "DOCUMENTO", "");
            //UcGeneralControl.Cargarlista("CODIGO", "DESCRIPC", "CIUDAD", cboSUCURSAL);
            UcGeneralControl2.Cargarlista("RCL", "RCL", "RECALADA", cboRCL);
            UcGeneralControl2.Cargarlista("CIT", "DSC", "ITEM_CAB", cboCIT);
            UcGeneralControl2.Cargarlista("SUCURSAL", "SUCURSAL", "HOJACLIE", cboSUCURSAL, "TERCERO ='" + cboTERCERO.SelectedValue.Trim() + "'");
            UcGeneralControl2.Cargarlista("CODIGO", "CIUDAD", "DESCRIPC", "CIUDAD", cboCIUDAD);
            UcGeneralControl2.Cargarlista("TIPO_PAGO", "NOM_TIPO", "PAGOS", cboTIPO_PAGO);
            UcGeneralControl2.Cargarlista("CEN_UTILID", "CUT_DESCRI", "TABCUTIL", cboCEN_UTILID);
            UcGeneralControl2.Cargarlista("SUB_UTILID", "CEN_UTILID", "TABCUTIL", cboSUB_UTILID);
            UcGeneralControl2.Cargarlista("CEN_COSTO", "CCO_DESCRI", "TABCCOST", cboCEN_COSTO);
            UcGeneralControl2.Cargarlista("SUB_COSTO", "CCO_DESCRI", "TABCCOST", cboSUB_COSTO);

            UcGeneralControl2.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");
            UcGeneralGrid.contr = (ContentPlaceHolder)Master.FindControl("MainContent");
        }
        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl2.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

        //protected void Page_PreRender(object sender, EventArgs e)
        //{
        //    //UcGeneralControl.CargarControles((ContentPlaceHolder)Master.FindControl("MainContent"));
        //    UcGeneralGrid.AddControls();

        //}

    }
}