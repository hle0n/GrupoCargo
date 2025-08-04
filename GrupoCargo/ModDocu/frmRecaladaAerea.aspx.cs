using System;
using Telerik.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using GrupoCargo.GeneralEntid;


namespace GrupoCargo.ModDocu
{
    public partial class frmRecaladaAerea : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack == true)
            {
                CargarPropiedades();

                if (RdteFCA.SelectedDate == null || RdteFCA.SelectedDate.ToString().Length == 0)
                {
                    RdteFCA.SelectedDate = DateTime.Today.Date;
                }
                if (RdteETA.SelectedDate == null || RdteETA.SelectedDate.ToString().Length == 0)
                {
                    RdteETA.SelectedDate = DateTime.Today.Date;
                }
                if (RdteFCNEXPOR.SelectedDate == null || RdteFCNEXPOR.SelectedDate.ToString().Length == 0)
                {
                    RdteFCNEXPOR.SelectedDate = DateTime.Today.Date;
                }
                if (RdteFCTERDOC.SelectedDate == null || RdteFCTERDOC.SelectedDate.ToString().Length == 0)
                {
                    RdteFCTERDOC.SelectedDate = DateTime.Today.Date;
                }
                if (RdteDEPARTURE.SelectedDate == null || RdteDEPARTURE.SelectedDate.ToString().Length == 0)
                {
                    RdteDEPARTURE.SelectedDate = DateTime.Today.Date;
                }
                
                // *********************  Time **************************
                if (RdtmHRA.SelectedTime == null || RdtmHRA.SelectedTime.ToString().Length == 0)
                {
                    RdtmHRA.SelectedTime = DateTime.Today.TimeOfDay;
                }
                if (RdtmHRETA.SelectedTime == null || RdtmHRETA.SelectedTime.ToString().Length == 0)
                {
                    RdtmHRETA.SelectedTime = DateTime.Today.TimeOfDay;
                }
                if (RdtmHRDEPART.SelectedTime == null || RdtmHRDEPART.SelectedTime.ToString().Length == 0)
                {
                    RdtmHRDEPART.SelectedTime = DateTime.Today.TimeOfDay;
                }

                if (RdtmHCNEXPOR.SelectedTime == null || RdtmHCNEXPOR.SelectedTime.ToString().Length == 0)
                {
                    RdtmHCNEXPOR.SelectedTime = DateTime.Today.TimeOfDay;
                }
                if (RdtmHRTERDOC.SelectedTime == null || RdtmHRTERDOC.SelectedTime.ToString().Length == 0)
                {
                    RdtmHRTERDOC.SelectedTime = DateTime.Today.TimeOfDay;
                }

            }

        }

        private void CargarPropiedades()
        {

            UcGeneralControl.Cargarlistapor("CODIGO", "NOMBRE", "AIRLINE", cboAIRLINE, "CODIGO", "");
            UcGeneralControl.Cargarlistapor("CODIGO", "NOMBRE", "AIRPORT", cboAIRPORT, "CODIGO","");
            UcGeneralControl.Cargarlista("CODIGO", "TRL", "DESCRIP", "TIPIMPOEXPO", cboTRL);
            UcGeneralControl.Cargarlista("CODIGO", "TGM", "NOMBRE", "TIPO_AGENCIAMIENTO", cboTGM);

            UcGeneralGrid.contr = (ContentPlaceHolder)Master.FindControl("MainContent");
            UcGeneralControl.CarControl = (ContentPlaceHolder)Master.FindControl("MainContent");
        }

        protected void cboGeneral_ItemsRequested(object sender, RadComboBoxItemsRequestedEventArgs e)
        {
            UcGeneralControl.Cargarlista(e.Text, ((Telerik.Web.UI.RadComboBox)(sender)));
        }

    }
}
