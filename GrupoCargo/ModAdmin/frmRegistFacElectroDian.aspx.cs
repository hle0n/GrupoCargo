using System;
using System.Web.UI.WebControls;
using System.Web;
using System.Data;

using Telerik.Web.UI;
namespace GrupoCargo.ModAdmin
{
    public partial class frmRegistFacElectroDian : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            CargarPropiedades();
        }


        private void CargarPropiedades()
        {
            UcGeneralControl.Cargarlista("DOCUMENTO", "DOCUMEN", "DOC_DESCRI", "DOCUMENT", cboDocumento);
            UcGeneralGrid.contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            UcGeneralControl.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");
        }


        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

    }
}