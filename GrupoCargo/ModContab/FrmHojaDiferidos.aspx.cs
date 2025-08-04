using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace GrupoCargo.ModContab
{
    public partial class FrmHojaDiferidos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {    
            UcGeneralControl.CampXDefectcab = UcGeneralControl.CampXDefectcab + ";MES=06";
            CargarPropiedades();
        }

        private void CargarPropiedades()
        {
            UcGeneralControl.Cargarlistapor("TERCERO", "TER_RAZONS", "TERCEROS", cboTERCERO, "TER_RAZONS", "");
            UcGeneralControl.Cargarlistapor("CEN_COSTO", "CCO_DESCRI", "TABCCOST", cboCEN_COSTO, "CCO_DESCRI", "SUB_COSTO = ''");
            UcGeneralControl.Cargarlistapor("DOCUMENTO", "DOC_DESCRI", "DOCUMENT", cboDOCUMENTO, "DOC_DESCRI", "");
            UcGeneralControl.Cargarlistapor("SUB_COSTO", "CCO_DESCRI", "TABCCOST", cboSUB_COSTO, "CEN_COSTO", "SUB_COSTO <> '000' AND SUB_COSTO <>''");
            UcGeneralControl.Cargarlistapor("CEN_UTILID", "CUT_DESCRI", "TABCUTIL", cboCEN_UTILID, "CUT_DESCRI", "");
            UcGeneralControl.Cargarlistapor("SUB_UTILID", "CUT_DESCRI", "TABCUTIL", cboSUB_UTILID, "CUT_DESCRI", "SUB_UTILID <> ''");
            UcGeneralControl.Cargarlistapor("COD_CUENTA", "CUE_DESCRI", "CUENTAS", cboCOD_CUENTA, "CUE_DESCRI", "");
            UcGeneralControl.Cargarlistapor("CIT", "DSC", "ITEM_CAB", cboCIT, "DSC", "");
            UcGeneralGrid.contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            UcGeneralControl.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");
        }

        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

    }
}